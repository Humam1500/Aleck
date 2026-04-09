namespace Aleck.Data;

using Aleck.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options)
    {

    }
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Favorites> Favorites { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
    new Category { Id = 1, Name = "Electronics" },
    new Category { Id = 2, Name = "Clothes" },
    new Category { Id = 3, Name = "Accessories" }


);
        modelBuilder.Entity<Product>().HasData(

        // Electronics (Category 1) - Sequential unique images
        new Product { Id = 1, Name = "Laptop Pro 1", Description = "High performance laptop", Price = 1200, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download.png", Stock = 10 },
        new Product { Id = 2, Name = "Laptop Pro 2", Description = "Gaming laptop", Price = 1400, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (1).png", Stock = 8 },
        new Product { Id = 3, Name = "Laptop Pro 3", Description = "Lightweight laptop", Price = 1100, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (2).png", Stock = 15 },
        new Product { Id = 4, Name = "Laptop Pro 4", Description = "Workstation laptop", Price = 1500, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (3).png", Stock = 6 },
        new Product { Id = 5, Name = "Laptop Pro 5", Description = "Affordable laptop", Price = 900, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (4).png", Stock = 20 },

        new Product { Id = 6, Name = "Smartphone 1", Description = "Flagship phone", Price = 800, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (5).png", Stock = 25 },
        new Product { Id = 7, Name = "Smartphone 2", Description = "Mid-range phone", Price = 600, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (6).png", Stock = 30 },
        new Product { Id = 8, Name = "Smartphone 3", Description = "Budget phone", Price = 400, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (7).png", Stock = 40 },
        new Product { Id = 9, Name = "Smartphone 4", Description = "Camera focused phone", Price = 900, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (8).png", Stock = 18 },
        new Product { Id = 10, Name = "Smartphone 5", Description = "Battery king phone", Price = 700, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (9).png", Stock = 22 },

        new Product { Id = 11, Name = "Tablet 1", Description = "10-inch tablet", Price = 300, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (10).png", Stock = 12 },
        new Product { Id = 12, Name = "Tablet 2", Description = "High-end tablet", Price = 500, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (11).png", Stock = 10 },
        new Product { Id = 13, Name = "Tablet 3", Description = "Budget tablet", Price = 200, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (12).png", Stock = 20 },
        new Product { Id = 14, Name = "Tablet 4", Description = "Tablet for students", Price = 250, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (13).png", Stock = 18 },
        new Product { Id = 15, Name = "Tablet 5", Description = "Tablet for gaming", Price = 450, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (14).png", Stock = 9 },

        new Product { Id = 16, Name = "Headphones 1", Description = "Wireless headphones", Price = 100, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (15).png", Stock = 50 },
        new Product { Id = 17, Name = "Headphones 2", Description = "Noise cancelling", Price = 150, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (16).png", Stock = 35 },
        new Product { Id = 18, Name = "Headphones 3", Description = "Gaming headset", Price = 120, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (17).png", Stock = 28 },
        new Product { Id = 19, Name = "Headphones 4", Description = "Studio headphones", Price = 200, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (18).png", Stock = 12 },
        new Product { Id = 20, Name = "Headphones 5", Description = "Budget headphones", Price = 50, CategoryId = 1, ImageUrl = "/Assets/electronic%20products/download (19).png", Stock = 60 },

        // Clothes (Category 2) - Sequential unique images
        new Product { Id = 41, Name = "T-Shirt 1", Description = "Cotton T-Shirt", Price = 20, CategoryId = 2, ImageUrl = "/Assets/clothes/download.png", Stock = 100 },
        new Product { Id = 42, Name = "T-Shirt 2", Description = "Slim fit T-Shirt", Price = 22, CategoryId = 2, ImageUrl = "/Assets/clothes/download (1).png", Stock = 90 },
        new Product { Id = 43, Name = "T-Shirt 3", Description = "Sport T-Shirt", Price = 25, CategoryId = 2, ImageUrl = "/Assets/clothes/download (2).png", Stock = 80 },
        new Product { Id = 44, Name = "T-Shirt 4", Description = "Oversized T-Shirt", Price = 30, CategoryId = 2, ImageUrl = "/Assets/clothes/download (3).png", Stock = 70 },
        new Product { Id = 45, Name = "T-Shirt 5", Description = "Premium T-Shirt", Price = 35, CategoryId = 2, ImageUrl = "/Assets/clothes/download (4).png", Stock = 60 },

        new Product { Id = 46, Name = "Jeans 1", Description = "Blue jeans", Price = 50, CategoryId = 2, ImageUrl = "/Assets/clothes/download (5).png", Stock = 40 },
        new Product { Id = 47, Name = "Jeans 2", Description = "Black jeans", Price = 55, CategoryId = 2, ImageUrl = "/Assets/clothes/download (6).png", Stock = 35 },
        new Product { Id = 48, Name = "Jeans 3", Description = "Slim jeans", Price = 60, CategoryId = 2, ImageUrl = "/Assets/clothes/download (7).png", Stock = 30 },
        new Product { Id = 49, Name = "Jeans 4", Description = "Ripped jeans", Price = 65, CategoryId = 2, ImageUrl = "/Assets/clothes/download (8).png", Stock = 25 },
        new Product { Id = 50, Name = "Jeans 5", Description = "Classic jeans", Price = 45, CategoryId = 2, ImageUrl = "/Assets/clothes/download (9).png", Stock = 50 },

        // Accessories (Category 3) - Sequential unique images
        new Product { Id = 71, Name = "Watch 1", Description = "Luxury watch", Price = 200, CategoryId = 3, ImageUrl = "/Assets/accessories/download.png", Stock = 15 },
        new Product { Id = 72, Name = "Watch 2", Description = "Sport watch", Price = 150, CategoryId = 3, ImageUrl = "/Assets/accessories/download (1).png", Stock = 20 },
        new Product { Id = 73, Name = "Watch 3", Description = "Smart watch", Price = 250, CategoryId = 3, ImageUrl = "/Assets/accessories/download (2).png", Stock = 18 },
        new Product { Id = 74, Name = "Watch 4", Description = "Classic watch", Price = 180, CategoryId = 3, ImageUrl = "/Assets/accessories/download (3).png", Stock = 12 },
        new Product { Id = 75, Name = "Watch 5", Description = "Budget watch", Price = 100, CategoryId = 3, ImageUrl = "/Assets/accessories/download (4).png", Stock = 30 }

        );


    }
}
