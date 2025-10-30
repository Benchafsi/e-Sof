using E_Sof_Api.Models;

namespace E_Sof_Api.Data;

public class DatabaseSeeder
{
    public static void Seed(EShopDbContext context)
    {
        // Exit if database already has data
        if(context.Categories.Any() || context.Products.Any())
        {
            return;
        }

        // Seed categories
        var categories = new List<Category>
        {
            new Category { Id = Guid.NewGuid(), Name = "Electronics", },
            new Category { Id = Guid.NewGuid(), Name = "Books", },
            new Category { Id = Guid.NewGuid(), Name = "Clothing", },
            new Category { Id = Guid.NewGuid(), Name = "Home & Kitchen", }
        };
        context.Categories.AddRange(categories);
        context.SaveChanges();

        // Seed products with realistic placeholder images and sample data
        var products = new List<Product>
        {
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Wireless Bluetooth Headphones",
                Code = "ELEC-001",
                Description = "High quality wireless headphones with noise cancellation.",
                Price = 99.99m,
                Stock = 120,
                ImageUrls =
                    new List<string>
                    {
                        "https://picsum.photos/seed/headphones1/600/400",
                        "https://picsum.photos/seed/headphones2/600/400"
                    },
                Colors = new List<string> { "Black", "White" },
                Tags = new List<string> { "Audio", "Wireless", "Bluetooth" },
                Categories = new List<Category> { categories.First(c => c.Name == "Electronics") },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Modern Ceramic Coffee Mug",
                Code = "HOME-005",
                Description = "Ceramic coffee mug with sleek design, microwave and dishwasher safe.",
                Price = 14.50m,
                Stock = 250,
                ImageUrls =
                    new List<string>
                    {
                        "https://picsum.photos/seed/mug1/600/400",
                        "https://picsum.photos/seed/mug2/600/400"
                    },
                Colors = new List<string> { "Blue", "Red", "White" },
                Tags = new List<string> { "Drinkware", "Kitchen" },
                Categories = new List<Category> { categories.First(c => c.Name == "Home & Kitchen") },
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Science Fiction Novel: The Last Colony",
                Code = "BOOK-123",
                Description = "A thrilling sci-fi novel that explores distant planets and futuristic societies.",
                Price = 22.95m,
                Stock = 80,
                ImageUrls = new List<string> { "https://picsum.photos/seed/book1/600/400" },
                Colors = new List<string> { "N/A" },
                Tags = new List<string> { "Books", "Sci-Fi", "Novel" },
                Categories = new List<Category> { categories.First(c => c.Name == "Books") },
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Men's Casual T-Shirt",
                Code = "CLOTH-210",
                Description = "Comfortable casual t-shirt made from 100% cotton.",
                Price = 18.00m,
                Stock = 150,
                ImageUrls =
                    new List<string>
                    {
                        "https://picsum.photos/seed/tshirt1/600/400",
                        "https://picsum.photos/seed/tshirt2/600/400"
                    },
                Colors = new List<string> { "Black", "Gray", "White" },
                Tags = new List<string> { "Apparel", "Casual", "Cotton" },
                Categories = new List<Category> { categories.First(c => c.Name == "Clothing") },
            }
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}
