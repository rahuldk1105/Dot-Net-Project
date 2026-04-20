// Services/ProductService.cs
// Returns the static in-memory product catalogue. No database used.
// GetAllProducts() is called by ChatController when building the AI prompt.

using FashionChatbot.Models;

namespace FashionChatbot.Services
{
    public class ProductService
    {
        // Returns all 15 hardcoded fashion products.
        // Coverage: casual / formal / streetwear / traditional / sporty styles,
        //           male / female / unisex gender,
        //           all three INR budget bands (< ₹500 | ₹500–1500 | > ₹1500).
        public List<Product> GetAllProducts()
        {
            return new List<Product>
            {
                // ── BELOW ₹500 ────────────────────────────────────────────────

                new Product
                {
                    Id = 1,
                    Name = "Cotton Basic Tee",
                    Category = "Tops",
                    Price = 299m,
                    Description = "A lightweight everyday white cotton t-shirt suitable for all body types.",
                    Tags = new List<string> { "casual", "white", "unisex", "daily-wear", "gym" }
                },

                new Product
                {
                    Id = 2,
                    Name = "Athletic Shorts",
                    Category = "Bottoms",
                    Price = 449m,
                    Description = "Breathable polyester shorts ideal for workouts and outdoor activity.",
                    Tags = new List<string> { "sporty", "black", "unisex", "gym", "casual" }
                },

                // ── ₹500 – ₹1500 ──────────────────────────────────────────────

                new Product
                {
                    Id = 3,
                    Name = "Striped Polo Shirt",
                    Category = "Tops",
                    Price = 599m,
                    Description = "Classic navy and white striped polo shirt — smart yet comfortable.",
                    Tags = new List<string> { "casual", "navy", "male", "daily-wear", "office" }
                },

                new Product
                {
                    Id = 4,
                    Name = "Sports Performance T-Shirt",
                    Category = "Tops",
                    Price = 699m,
                    Description = "Moisture-wicking red sports t-shirt built for intense gym sessions.",
                    Tags = new List<string> { "sporty", "red", "male", "gym", "athletic" }
                },

                new Product
                {
                    Id = 5,
                    Name = "Floral Kurti",
                    Category = "Ethnic Wear",
                    Price = 799m,
                    Description = "Vibrant multicolour floral print kurti in breathable cotton fabric.",
                    Tags = new List<string> { "traditional", "multicolor", "female", "casual", "festival" }
                },

                new Product
                {
                    Id = 6,
                    Name = "Jogger Pants",
                    Category = "Bottoms",
                    Price = 849m,
                    Description = "Comfortable grey jogger pants with an elasticated waist and tapered fit.",
                    Tags = new List<string> { "sporty", "casual", "grey", "unisex", "gym", "daily-wear" }
                },

                new Product
                {
                    Id = 7,
                    Name = "White Formal Shirt",
                    Category = "Tops",
                    Price = 899m,
                    Description = "Crisp white cotton formal shirt with a regular collar — office-ready.",
                    Tags = new List<string> { "formal", "white", "male", "office", "professional" }
                },

                new Product
                {
                    Id = 8,
                    Name = "Flowy Midi Skirt",
                    Category = "Bottoms",
                    Price = 999m,
                    Description = "Pastel flowy midi skirt that transitions easily from brunch to a casual party.",
                    Tags = new List<string> { "casual", "pastel", "female", "daily-wear", "party" }
                },

                new Product
                {
                    Id = 9,
                    Name = "Printed Palazzo Pants",
                    Category = "Bottoms",
                    Price = 1099m,
                    Description = "Wide-leg palazzo pants with a traditional block print — festive yet breezy.",
                    Tags = new List<string> { "traditional", "casual", "multicolor", "female", "festival", "daily-wear" }
                },

                new Product
                {
                    Id = 10,
                    Name = "Black Casual Hoodie",
                    Category = "Tops",
                    Price = 1199m,
                    Description = "Oversized black pullover hoodie with a kangaroo pocket — streetwear staple.",
                    Tags = new List<string> { "casual", "streetwear", "black", "unisex", "daily-wear" }
                },

                new Product
                {
                    Id = 11,
                    Name = "Blue Denim Jeans",
                    Category = "Bottoms",
                    Price = 1299m,
                    Description = "Classic straight-fit blue denim jeans that pair with almost anything.",
                    Tags = new List<string> { "casual", "streetwear", "blue", "unisex", "daily-wear" }
                },

                // ── ABOVE ₹1500 ───────────────────────────────────────────────

                new Product
                {
                    Id = 12,
                    Name = "Graphic Bomber Jacket",
                    Category = "Outerwear",
                    Price = 1799m,
                    Description = "Bold dark-green bomber jacket with a graphic back print — streetwear essential.",
                    Tags = new List<string> { "streetwear", "dark", "male", "casual", "party" }
                },

                new Product
                {
                    Id = 13,
                    Name = "Formal Blazer",
                    Category = "Outerwear",
                    Price = 2199m,
                    Description = "Slim-fit navy formal blazer suited for the office, conferences, or evening events.",
                    Tags = new List<string> { "formal", "navy", "unisex", "office", "party", "professional" }
                },

                new Product
                {
                    Id = 14,
                    Name = "Embellished Party Dress",
                    Category = "Dresses",
                    Price = 2499m,
                    Description = "Elegant black embellished midi dress designed for parties and evening outings.",
                    Tags = new List<string> { "party", "black", "female", "evening", "festive", "formal" }
                },

                new Product
                {
                    Id = 15,
                    Name = "Ethnic Sherwani Set",
                    Category = "Ethnic Wear",
                    Price = 3999m,
                    Description = "Regal cream silk sherwani with intricate embroidery — perfect for weddings and festivals.",
                    Tags = new List<string> { "traditional", "cream", "male", "festival", "wedding", "formal" }
                }
            };
        }
    }
}
