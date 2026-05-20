using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EcommerceWeb1.Models;

namespace EcommerceWeb1.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            builder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Nike Air Max 270", Description = "Lightweight running shoes with Air cushioning", Price = 8500, Stock = 25, ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400" },
                new Product { Id = 2, Name = "Adidas Ultraboost 22", Description = "High performance running shoes", Price = 12000, Stock = 15, ImageUrl = "https://images.unsplash.com/photo-1608231387042-66d1773070a5?w=400" },
                new Product { Id = 3, Name = "Casual Leather Loafers", Description = "Premium leather slip-on loafers for men", Price = 4500, Stock = 30, ImageUrl = "https://images.unsplash.com/photo-1533867617858-e7b97e060509?w=400" },
                new Product { Id = 4, Name = "Neutrogena Face Wash", Description = "Oil-free acne fighting face wash 200ml", Price = 850, Stock = 50, ImageUrl = "https://images.unsplash.com/photo-1556228578-8c89e6adf883?w=400" },
                new Product { Id = 5, Name = "Himalaya Body Lotion", Description = "Moisturizing body lotion with aloe vera 400ml", Price = 650, Stock = 40, ImageUrl = "https://images.unsplash.com/photo-1598440947619-2c35fc9aa908?w=400" },
                new Product { Id = 6, Name = "Vitamin C Face Serum", Description = "Brightening face serum with Vitamin C 30ml", Price = 1200, Stock = 35, ImageUrl = "https://images.unsplash.com/photo-1620916566398-39f1143ab7be?w=400" },
                new Product { Id = 7, Name = "Samsung Galaxy A54", Description = "6.4 inch display, 5000mAh battery, 128GB", Price = 65000, Stock = 10, ImageUrl = "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=400" },
                new Product { Id = 8, Name = "Infinix Hot 30", Description = "6.78 inch HD+ display, 5000mAh, 64GB", Price = 28000, Stock = 20, ImageUrl = "https://images.unsplash.com/photo-1574944985070-8f3ebc6b79d2?w=400" },
                new Product { Id = 9, Name = "iPhone 13", Description = "A15 Bionic chip, 128GB, Super Retina XDR", Price = 150000, Stock = 8, ImageUrl = "https://images.unsplash.com/photo-1632633173522-47456de71b76?w=400" },
                new Product { Id = 10, Name = "Men Slim Fit Shirt", Description = "Cotton formal shirt for men - M/L/XL", Price = 1200, Stock = 45, ImageUrl = "https://images.unsplash.com/photo-1596755094514-f87e34085b2c?w=400" },
                new Product { Id = 11, Name = "Women Printed Kurti", Description = "Summer collection printed kurti", Price = 950, Stock = 35, ImageUrl = "https://images.unsplash.com/photo-1583391733956-3750e0ff4e8b?w=400" },
                new Product { Id = 12, Name = "Kids Denim Jeans", Description = "Stretchable denim jeans for kids age 5-12", Price = 800, Stock = 28, ImageUrl = "https://images.unsplash.com/photo-1541099649105-f69ad21f3246?w=400" },
                new Product { Id = 13, Name = "Organic Green Tea", Description = "Pure organic green tea 100 tea bags", Price = 450, Stock = 70, ImageUrl = "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=400" },
                new Product { Id = 14, Name = "Nestle Milk Pack 1L", Description = "Full cream UHT milk 1 liter", Price = 180, Stock = 100, ImageUrl = "https://images.unsplash.com/photo-1550583724-b2692b85b150?w=400" },
                new Product { Id = 15, Name = "Mixed Dry Fruits Pack", Description = "Premium mix of almonds, cashews & raisins 500g", Price = 1800, Stock = 40, ImageUrl = "https://images.unsplash.com/photo-1536591375667-b7a1c7f85d5d?w=400" }
            );
        }
    }
}
