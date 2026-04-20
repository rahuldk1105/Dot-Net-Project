// Models/Product.cs
// Represents a single fashion product in the static product catalogue.
// Used by ProductService (to build the list) and AIService (to format the AI prompt).

namespace FashionChatbot.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;

        // Keywords covering style, colour, gender, and occasion
        public List<string> Tags { get; set; } = new();
    }
}
