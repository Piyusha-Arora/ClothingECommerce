using ClothingECommerce.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClothingECommerce.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed Categories
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Men's Clothing", Description = "Clothing for men" },
                new Category { Id = 2, Name = "Women's Clothing", Description = "Clothing for women" },
                new Category { Id = 3, Name = "Kids' Clothing", Description = "Clothing for children" },
                new Category { Id = 4, Name = "Accessories", Description = "Fashion accessories" }
            );

            // Seed Products
            builder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Classic White T-Shirt",
                    Description = "Premium cotton white t-shirt for everyday wear",
                    Price = 25.99m,
                    ImageUrl = "/images/products/whitetshirt.jpg",
                    CategoryId = 1,
                    Size = "M",
                    Color = "White",
                    StockQuantity = 100
                },
                new Product
                {
                    Id = 2,
                    Name = "Blue Denim Jeans",
                    Description = "Classic blue denim jeans with perfect fit",
                    Price = 59.99m,
                    ImageUrl = "/images/products/denimjeans.jpg",
                    CategoryId = 1,
                    Size = "32",
                    Color = "Blue",
                    StockQuantity = 75
                },
                new Product
                {
                    Id = 3,
                    Name = "Floral Summer Dress",
                    Description = "Beautiful floral summer dress for women",
                    Price = 79.99m,
                    ImageUrl = "/images/products/floralsummerdress.jpg",
                    CategoryId = 2,
                    Size = "S",
                    Color = "Pink",
                    StockQuantity = 50
                },
                new Product
                {
                    Id = 4,
                    Name = "Kids Rainbow Hoodie",
                    Description = "Colorful rainbow hoodie for kids",
                    Price = 39.99m,
                    ImageUrl = "/images/products/kidsrainbowhoodie.jpg",
                    CategoryId = 3,
                    Size = "8-10",
                    Color = "Rainbow",
                    StockQuantity = 60
                }
            );
        }
    }
}
