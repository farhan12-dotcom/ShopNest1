using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcommerceWeb1.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, "Lightweight running shoes with Air cushioning", "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400", "Nike Air Max 270", 8500m, 25 },
                    { 2, "High performance running shoes", "https://images.unsplash.com/photo-1608231387042-66d1773070a5?w=400", "Adidas Ultraboost 22", 12000m, 15 },
                    { 3, "Premium leather slip-on loafers for men", "https://images.unsplash.com/photo-1533867617858-e7b97e060509?w=400", "Casual Leather Loafers", 4500m, 30 },
                    { 4, "Oil-free acne fighting face wash 200ml", "https://images.unsplash.com/photo-1556228578-8c89e6adf883?w=400", "Neutrogena Face Wash", 850m, 50 },
                    { 5, "Moisturizing body lotion with aloe vera 400ml", "https://images.unsplash.com/photo-1598440947619-2c35fc9aa908?w=400", "Himalaya Body Lotion", 650m, 40 },
                    { 6, "Brightening face serum with Vitamin C 30ml", "https://images.unsplash.com/photo-1620916566398-39f1143ab7be?w=400", "Vitamin C Face Serum", 1200m, 35 },
                    { 7, "6.4 inch display, 5000mAh battery, 128GB", "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=400", "Samsung Galaxy A54", 65000m, 10 },
                    { 8, "6.78 inch HD+ display, 5000mAh, 64GB", "https://images.unsplash.com/photo-1574944985070-8f3ebc6b79d2?w=400", "Infinix Hot 30", 28000m, 20 },
                    { 9, "A15 Bionic chip, 128GB, Super Retina XDR", "https://images.unsplash.com/photo-1632633173522-47456de71b76?w=400", "iPhone 13", 150000m, 8 },
                    { 10, "Cotton formal shirt for men - M/L/XL", "https://images.unsplash.com/photo-1596755094514-f87e34085b2c?w=400", "Men Slim Fit Shirt", 1200m, 45 },
                    { 11, "Summer collection printed kurti", "https://images.unsplash.com/photo-1583391733956-3750e0ff4e8b?w=400", "Women Printed Kurti", 950m, 35 },
                    { 12, "Stretchable denim jeans for kids age 5-12", "https://images.unsplash.com/photo-1541099649105-f69ad21f3246?w=400", "Kids Denim Jeans", 800m, 28 },
                    { 13, "Pure organic green tea 100 tea bags", "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=400", "Organic Green Tea", 450m, 70 },
                    { 14, "Full cream UHT milk 1 liter", "https://images.unsplash.com/photo-1550583724-b2692b85b150?w=400", "Nestle Milk Pack 1L", 180m, 100 },
                    { 15, "Premium mix of almonds, cashews & raisins 500g", "https://images.unsplash.com/photo-1536591375667-b7a1c7f85d5d?w=400", "Mixed Dry Fruits Pack", 1800m, 40 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);
        }
    }
}
