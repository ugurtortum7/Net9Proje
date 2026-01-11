using Net9Proje.Core.Entities;

namespace Net9Proje.Data.Seed;

public static class DataSeeder
{
    public static void SeedData(AppDbContext context)
    {
        // Check if data already exists
        if (context.Users.Any())
        {
            return; // Database has been seeded
        }

        // Seed Users
        var users = new List<User>
        {
            new User
            {
                Username = "admin",
                Email = "admin@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new User
            {
                Username = "user1",
                Email = "user1@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!"),
                Role = "User",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        context.Users.AddRange(users);
        context.SaveChanges();

        // Seed Categories
        var categories = new List<Category>
        {
            new Category { Name = "Elektronik", Description = "Elektronik ürünler", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Category { Name = "Giyim", Description = "Giyim ürünleri", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Category { Name = "Kitap", Description = "Kitaplar ve dergiler", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        context.Categories.AddRange(categories);
        context.SaveChanges();

        // Seed Products
        var products = new List<Product>
        {
            new Product { Name = "Laptop", Description = "Yüksek performanslı laptop", Price = 15000, Stock = 10, CategoryId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Name = "Telefon", Description = "Akıllı telefon", Price = 8000, Stock = 20, CategoryId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Name = "Kulaklık", Description = "Bluetooth kulaklık", Price = 500, Stock = 50, CategoryId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Name = "Tişört", Description = "Pamuklu tişört", Price = 150, Stock = 100, CategoryId = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Name = "Pantolon", Description = "Kot pantolon", Price = 300, Stock = 75, CategoryId = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Name = "Ayakkabı", Description = "Spor ayakkabı", Price = 800, Stock = 30, CategoryId = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Name = "Roman", Description = "Bestseller roman", Price = 50, Stock = 200, CategoryId = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Name = "Bilim Kitabı", Description = "Popüler bilim kitabı", Price = 75, Stock = 150, CategoryId = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Name = "Dergi", Description = "Teknoloji dergisi", Price = 25, Stock = 300, CategoryId = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Product { Name = "Çocuk Kitabı", Description = "Eğitici çocuk kitabı", Price = 40, Stock = 180, CategoryId = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        context.Products.AddRange(products);
        context.SaveChanges();

        // Seed Reviews
        var reviews = new List<Review>
        {
            new Review { Rating = 5, Comment = "Harika ürün, çok memnunum!", UserId = 2, ProductId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Review { Rating = 4, Comment = "İyi ama biraz pahalı", UserId = 2, ProductId = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Review { Rating = 5, Comment = "Ses kalitesi mükemmel", UserId = 2, ProductId = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Review { Rating = 3, Comment = "Ortalama kalite", UserId = 2, ProductId = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Review { Rating = 4, Comment = "Çok güzel bir kitap", UserId = 2, ProductId = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        context.Reviews.AddRange(reviews);
        context.SaveChanges();
    }
}
