// Controllers/ChatController.cs
// Handles all chat-related routes for the FashionChatbot application.
//
// Routes:
//   GET  /  or  /chat        → Index()  — clears session, seeds first bot message, renders view
//   POST /chat/send          → Send()   — receives user message, returns next bot reply as JSON

using System.Text.Json;
using FashionChatbot.Models;
using FashionChatbot.Services;
using Microsoft.AspNetCore.Mvc;

namespace FashionChatbot.Controllers
{
    public class ChatController : Controller
    {
        // Session key used to store / retrieve the conversation history
        private const string SessionKey = "ChatHistory";

        private readonly AIService             _aiService;
        private readonly ProductService        _productService;
        private readonly IHttpContextAccessor  _accessor;

        public ChatController(
            AIService            aiService,
            ProductService       productService,
            IHttpContextAccessor httpContextAccessor)
        {
            _aiService      = aiService;
            _productService = productService;
            _accessor       = httpContextAccessor;
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        // Deserialise the history from session, or return an empty list if none exists yet.
        private List<ChatMessage> LoadHistory()
        {
            var json = _accessor.HttpContext!.Session.GetString(SessionKey);
            if (string.IsNullOrEmpty(json))
                return new List<ChatMessage>();

            return JsonSerializer.Deserialize<List<ChatMessage>>(json) ?? new List<ChatMessage>();
        }

        // Serialise and persist the history back to session.
        private void SaveHistory(List<ChatMessage> history)
        {
            var json = JsonSerializer.Serialize(history);
            _accessor.HttpContext!.Session.SetString(SessionKey, json);
        }

        // ── Route 1 — GET / or /chat ──────────────────────────────────────────

        public IActionResult Index()
        {
            // Clear any previous conversation so every page load starts fresh
            _accessor.HttpContext!.Session.Clear();

            // Seed the history with the chatbot's opening message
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

            // Pass the history as the view model so the view can render the first message
            return View(history);
        }

        // ── Route 2 — POST /chat/send ─────────────────────────────────────────

        [HttpPost]
        public async Task<IActionResult> Send([FromBody] SendRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.UserMessage))
                return Json(new { reply = "I didn't catch that. Could you please type your answer?" });

            // Load current conversation from session
            var history = LoadHistory();

            // Append the user's latest message
            history.Add(new ChatMessage { Role = "user", Content = request.UserMessage.Trim() });

            // Count how many user turns have happened (determines which step we are on)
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
                    // All 5 preferences collected — call the AI for recommendations
                    var products = _productService.GetAllProducts();
                    botReply = await _aiService.GetRecommendationAsync(history, products);
                    break;

                default:
                    // Conversation is complete; guide the user to restart
                    botReply = "We've already found your picks! " +
                               "Refresh the page to start a new style session.";
                    break;
            }

            // Append the bot's reply to the history
            history.Add(new ChatMessage { Role = "assistant", Content = botReply });

            // Persist the updated history back to session
            SaveHistory(history);

            return Json(new { reply = botReply });
        }
    }

    // ── Request DTO ───────────────────────────────────────────────────────────
    // Matches the JSON body sent by chat.js:  { "userMessage": "..." }

    public class SendRequest
    {
        public string UserMessage { get; set; } = string.Empty;
    }
}
