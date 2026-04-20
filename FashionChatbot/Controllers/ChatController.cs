// Controllers/ChatController.cs
// Handles all chat-related routes for the FashionChatbot application.
//
// Routes:
//   GET  /  or  /chat          → Index()         — clears session, seeds first bot message, renders view
//   POST /chat/send            → Send()          — receives user message, returns next bot reply as JSON
//   POST /chat/fetchProducts   → FetchProducts() — calls Google Custom Search API, returns image + product URL

using System.Text.Json;
using FashionChatbot.Models;
using FashionChatbot.Services;
using Microsoft.AspNetCore.Mvc;

namespace FashionChatbot.Controllers
{
    public class ChatController : Controller
    {
        private const string SessionKey = "ChatHistory";

        private readonly AIService            _aiService;
        private readonly ProductService       _productService;
        private readonly IHttpContextAccessor _accessor;
        private readonly IHttpClientFactory   _httpClientFactory;
        private readonly IConfiguration       _config;

        public ChatController(
            AIService            aiService,
            ProductService       productService,
            IHttpContextAccessor httpContextAccessor,
            IHttpClientFactory   httpClientFactory,
            IConfiguration       config)
        {
            _aiService         = aiService;
            _productService    = productService;
            _accessor          = httpContextAccessor;
            _httpClientFactory = httpClientFactory;
            _config            = config;
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private List<ChatMessage> LoadHistory()
        {
            var json = _accessor.HttpContext!.Session.GetString(SessionKey);
            if (string.IsNullOrEmpty(json))
                return new List<ChatMessage>();
            return JsonSerializer.Deserialize<List<ChatMessage>>(json) ?? new List<ChatMessage>();
        }

        private void SaveHistory(List<ChatMessage> history)
        {
            var json = JsonSerializer.Serialize(history);
            _accessor.HttpContext!.Session.SetString(SessionKey, json);
        }

        // ── Route 1 — GET / or /chat ──────────────────────────────────────────

        public IActionResult Index()
        {
            _accessor.HttpContext!.Session.Clear();

            var history = new List<ChatMessage>
            {
                new ChatMessage
                {
                    Role    = "assistant",
                    Content = "Hi! I am your personal style assistant. Let me help you find the " +
                              "perfect outfit. First, what is your preferred style? " +
                              "(Casual / Formal / Streetwear / Traditional / Sporty)"
                }
            };

            SaveHistory(history);
            return View(history);
        }

        // ── Route 2 — POST /chat/send ─────────────────────────────────────────

        [HttpPost]
        public async Task<IActionResult> Send([FromBody] SendRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.UserMessage))
                return Json(new { reply = "I didn't catch that. Could you please type your answer?" });

            var history = LoadHistory();
            history.Add(new ChatMessage { Role = "user", Content = request.UserMessage.Trim() });

            var userCount = history.Count(m => m.Role == "user");

            string botReply;

            switch (userCount)
            {
                case 1:
                    botReply = "Got it! What colours do you usually prefer? " +
                               "(Example: black, white, pastels, bright colours)";
                    break;

                case 2:
                    botReply = "Nice! What is your gender? (Male / Female / Unisex)";
                    break;

                case 3:
                    botReply = "What is your budget range? " +
                               "(Below 500 / 500-1500 / Above 1500 in INR)";
                    break;

                case 4:
                    botReply = "Almost there! What occasion are you shopping for? " +
                               "(Daily wear / Office / Party / Festival / Gym)";
                    break;

                case 5:
                    var products = _productService.GetAllProducts();
                    botReply = await _aiService.GetRecommendationAsync(history, products);
                    break;

                default:
                    botReply = "We've already found your picks! " +
                               "Refresh the page to start a new style session.";
                    break;
            }

            history.Add(new ChatMessage { Role = "assistant", Content = botReply });
            SaveHistory(history);

            return Json(new { reply = botReply });
        }

        // ── Route 3 — POST /chat/fetchProducts ───────────────────────────────
        // Called by chat.js once per recommended product.
        // Queries the Google Custom Search API for an image and a product page link.
        // Returns: { imageUrl: "...", productUrl: "..." }
        // On any failure: { imageUrl: "", productUrl: "" }

        [HttpPost]
        public async Task<IActionResult> FetchProducts([FromBody] FetchProductsRequest request)
        {
            var fallback = new { imageUrl = string.Empty, productUrl = string.Empty };

            try
            {
                var apiKey = _config["GoogleSearch:ApiKey"]         ?? string.Empty;
                var cx     = _config["GoogleSearch:SearchEngineId"] ?? string.Empty;
                var query  = request?.SearchQuery?.Trim()           ?? string.Empty;

                // Return fallback immediately if config is not filled in
                if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(cx) || string.IsNullOrEmpty(query))
                    return Json(fallback);

                var encodedQuery = Uri.EscapeDataString(query);
                var url = "https://www.googleapis.com/customsearch/v1" +
                          $"?key={apiKey}&cx={cx}&q={encodedQuery}&searchType=image&num=1";

                var client   = _httpClientFactory.CreateClient();
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return Json(fallback);

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                // Guard: no results returned
                if (!doc.RootElement.TryGetProperty("items", out var items) ||
                    items.GetArrayLength() == 0)
                    return Json(fallback);

                var first      = items[0];
                var imageUrl   = first.GetProperty("link").GetString()              ?? string.Empty;
                var productUrl = first.GetProperty("image")
                                      .GetProperty("contextLink").GetString()       ?? string.Empty;

                return Json(new { imageUrl, productUrl });
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ChatController] FetchProducts failed: {ex.Message}");
                return Json(fallback);
            }
        }
    }

    // ── Request DTOs ──────────────────────────────────────────────────────────

    public class SendRequest
    {
        public string UserMessage { get; set; } = string.Empty;
    }

    public class FetchProductsRequest
    {
        public string SearchQuery { get; set; } = string.Empty;
    }
}
