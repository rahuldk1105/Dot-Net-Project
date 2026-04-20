// Services/AIService.cs
// Handles all communication with the Google Gemini API.
// Reads from appsettings.json → AISettings:{ ApiKey, Endpoint, Model }
//
// Full request URL:  {Endpoint}/{Model}:generateContent?key={ApiKey}
// Example:           https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key=...
//
// Uses IHttpClientFactory so the service can be registered as Scoped
// (via AddScoped<AIService>()) independently of AddHttpClient<AIService>().

using System.Text;
using System.Text.Json;
using FashionChatbot.Models;

namespace FashionChatbot.Services
{
    public class AIService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiKey;
        private readonly string _endpoint;
        private readonly string _model;

        // IHttpClientFactory is registered by AddHttpClient() / AddHttpClient<AIService>().
        // IConfiguration reads AISettings values from appsettings.json.
        public AIService(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _apiKey            = config["AISettings:ApiKey"]   ?? string.Empty;
            _endpoint          = config["AISettings:Endpoint"] ?? string.Empty;
            _model             = config["AISettings:Model"]    ?? string.Empty;
        }

        // Calls the Gemini API with the full conversation history and product catalogue.
        // Returns the model's reply text, or a friendly error string on failure.
        //
        // Parameters:
        //   conversationHistory — all user/assistant messages collected so far in the session
        //   products            — the complete product catalogue from ProductService
        public async Task<string> GetRecommendationAsync(
            List<ChatMessage> conversationHistory,
            List<Product> products)
        {
            try
            {
                // 1. Format the product catalogue as readable text for the system instruction
                var productListBuilder = new StringBuilder();
                productListBuilder.AppendLine("Available products:");
                foreach (var p in products)
                {
                    productListBuilder.AppendLine(
                        $"- [{p.Id}] {p.Name} | Category: {p.Category} | Price: ₹{p.Price} " +
                        $"| Tags: {string.Join(", ", p.Tags)}");
                    productListBuilder.AppendLine($"  {p.Description}");
                }

                // 2. System instruction — goes in "system_instruction", NOT inside contents.
                //    Instructs Gemini to return ONLY a raw JSON array (no markdown, no prose).
                var systemPrompt =
                    "You are a fashion recommendation assistant. Based on the user preferences " +
                    "and product list given, recommend exactly 3 products.\n\n" +
                    "IMPORTANT: You must respond ONLY with a valid JSON array. " +
                    "No explanation, no markdown, no extra text. Just the raw JSON array.\n\n" +
                    "Format:\n" +
                    "[\n" +
                    "  {\n" +
                    "    \"name\": \"product name from the catalogue\",\n" +
                    "    \"price\": \"₹999\",\n" +
                    "    \"reason\": \"one sentence why it matches\",\n" +
                    "    \"searchQuery\": \"short google shopping search query for this product\"\n" +
                    "  }\n" +
                    "]\n\n" +
                    productListBuilder.ToString();

                var systemInstruction = new
                {
                    parts = new[] { new { text = systemPrompt } }
                };

                // 3. Build the contents array.
                //    Gemini rules:
                //      - Roles are "user" and "model" ("assistant" must be renamed to "model")
                //      - Each entry uses "parts": [{ "text": "..." }] instead of "content": "..."
                //      - First entry must always be role "user" — skip any leading "assistant" messages
                //    The session history begins with the bot greeting (role="assistant"), so we
                //    SkipWhile to guarantee the array starts with role "user".
                var contents = conversationHistory
                    .Where(m => m.Role == "user" || m.Role == "assistant")
                    .SkipWhile(m => m.Role != "user")
                    .Select(m => new
                    {
                        role  = m.Role == "assistant" ? "model" : "user",
                        parts = new[] { new { text = m.Content } }
                    })
                    .ToList<object>();

                // 4. Serialise request body in Gemini generateContent format:
                //    {
                //      "system_instruction": { "parts": [{ "text": "..." }] },
                //      "contents": [
                //        { "role": "user",  "parts": [{ "text": "..." }] },
                //        { "role": "model", "parts": [{ "text": "..." }] }
                //      ]
                //    }
                var requestBody = new
                {
                    system_instruction = systemInstruction,
                    contents           = contents
                };

                var jsonBody    = JsonSerializer.Serialize(requestBody);
                var httpContent = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                // 5. Build full URL — Gemini uses the API key as a query parameter, not a header.
                //    Two supported appsettings formats:
                //      A) Endpoint is already a full URL (contains ":generateContent"):
                //         e.g. "https://.../models/gemini-flash-latest:generateContent"
                //         → append "?key={apiKey}" directly
                //      B) Endpoint is the base URL and Model is set separately:
                //         e.g. Endpoint = "https://.../models", Model = "gemini-2.0-flash"
                //         → build "{endpoint}/{model}:generateContent?key={apiKey}"
                var requestUrl = _endpoint.Contains(":generateContent")
                    ? $"{_endpoint}?key={_apiKey}"
                    : $"{_endpoint}/{_model}:generateContent?key={_apiKey}";

                var client   = _httpClientFactory.CreateClient();
                var response = await client.PostAsync(requestUrl, httpContent);
                response.EnsureSuccessStatusCode();

                // 6. Parse response — Gemini generateContent returns:
                //    { "candidates": [ { "content": { "parts": [ { "text": "..." } ] } } ] }
                var responseJson = await response.Content.ReadAsStringAsync();
                using var doc    = JsonDocument.Parse(responseJson);

                var replyContent = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                if (replyContent == null)
                    return "I received a response but it was empty. Please try again.";

                // Gemini sometimes wraps JSON in markdown code fences despite the instruction.
                // Strip them so the front end receives a clean JSON string.
                var cleaned = replyContent.Trim();
                if (cleaned.StartsWith("```"))
                {
                    cleaned = System.Text.RegularExpressions.Regex.Replace(
                                  cleaned, @"^```[a-zA-Z]*\n?", "").TrimStart();
                    cleaned = System.Text.RegularExpressions.Regex.Replace(
                                  cleaned, @"\n?```\s*$", "").TrimEnd();
                }
                return cleaned;
            }
            catch (Exception ex)
            {
                // Log the real error to the console so it is visible during development.
                // The user only ever sees the friendly message below.
                Console.Error.WriteLine($"[AIService] GetRecommendationAsync failed: {ex.Message}");
                return "Sorry, I could not fetch recommendations right now. Please try again.";
            }
        }
    }
}
