using Microsoft.EntityFrameworkCore;
using ProductManagement.Web.Models;

namespace ProductManagement.Web.Data;

public static class DbSeeder
{
    public static void Initialize(AppDbContext db)
    {
        // Use migrations when they exist, otherwise create the schema directly.
        if (db.Database.GetMigrations().Any()) db.Database.Migrate();
        else db.Database.EnsureCreated();

        if (db.Categories.Any()) return;

        var electronics = new Category { Name = "Electronics", Description = "Gadgets and devices" };
        var books       = new Category { Name = "Books",       Description = "Printed and digital books" };
        var clothing    = new Category { Name = "Clothing",    Description = "Apparel and accessories" };
        var grocery     = new Category { Name = "Grocery",     Description = "Food and daily items" };
        db.Categories.AddRange(electronics, books, clothing, grocery);

        db.Products.AddRange(
            new Product { Name = "Wireless Mouse",   Description = "2.4 GHz optical mouse", Price = 15.99m,  Quantity = 40, Category = electronics, CreatedAt = DateTime.UtcNow.AddDays(-9) },
            new Product { Name = "USB-C Charger",    Description = "30W fast charger",       Price = 24.50m,  Quantity = 3,  Category = electronics, CreatedAt = DateTime.UtcNow.AddDays(-8) },
            new Product { Name = "Mechanical Keyboard", Description = "Blue switches",       Price = 79.00m,  Quantity = 12, Category = electronics, CreatedAt = DateTime.UtcNow.AddDays(-7) },
            new Product { Name = "Clean Code",       Description = "Robert C. Martin",       Price = 33.75m,  Quantity = 8,  Category = books,       CreatedAt = DateTime.UtcNow.AddDays(-6) },
            new Product { Name = "ASP.NET Core in Action", Description = "Andrew Lock",      Price = 45.00m,  Quantity = 0,  Category = books,       CreatedAt = DateTime.UtcNow.AddDays(-5) },
            new Product { Name = "Cotton T-Shirt",   Description = "Unisex, size M",         Price = 9.99m,   Quantity = 60, Category = clothing,    CreatedAt = DateTime.UtcNow.AddDays(-4) },
            new Product { Name = "Denim Jacket",     Description = "Slim fit",               Price = 59.90m,  Quantity = 5,  Category = clothing,    CreatedAt = DateTime.UtcNow.AddDays(-3) },
            new Product { Name = "Basmati Rice 5kg", Description = "Long grain",             Price = 12.25m,  Quantity = 25, Category = grocery,     CreatedAt = DateTime.UtcNow.AddDays(-2) },
            new Product { Name = "Olive Oil 1L",     Description = "Extra virgin",           Price = 11.40m,  Quantity = 2,  Category = grocery,     CreatedAt = DateTime.UtcNow.AddDays(-1) });
        db.SaveChanges();
    }
}
