using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Aleck.Migrations
{
    /// <inheritdoc />
    public partial class Add100Products : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Electronics" },
                    { 2, "Clothes" },
                    { 3, "Accessories" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, 1, "High performance laptop", "https://via.placeholder.com/300", "Laptop Pro 1", 1200.0, 10 },
                    { 2, 1, "Gaming laptop", "https://via.placeholder.com/300", "Laptop Pro 2", 1400.0, 8 },
                    { 3, 1, "Lightweight laptop", "https://via.placeholder.com/300", "Laptop Pro 3", 1100.0, 15 },
                    { 4, 1, "Workstation laptop", "https://via.placeholder.com/300", "Laptop Pro 4", 1500.0, 6 },
                    { 5, 1, "Affordable laptop", "https://via.placeholder.com/300", "Laptop Pro 5", 900.0, 20 },
                    { 6, 1, "Flagship phone", "https://via.placeholder.com/300", "Smartphone 1", 800.0, 25 },
                    { 7, 1, "Mid-range phone", "https://via.placeholder.com/300", "Smartphone 2", 600.0, 30 },
                    { 8, 1, "Budget phone", "https://via.placeholder.com/300", "Smartphone 3", 400.0, 40 },
                    { 9, 1, "Camera focused phone", "https://via.placeholder.com/300", "Smartphone 4", 900.0, 18 },
                    { 10, 1, "Battery king phone", "https://via.placeholder.com/300", "Smartphone 5", 700.0, 22 },
                    { 11, 1, "10-inch tablet", "https://via.placeholder.com/300", "Tablet 1", 300.0, 12 },
                    { 12, 1, "High-end tablet", "https://via.placeholder.com/300", "Tablet 2", 500.0, 10 },
                    { 13, 1, "Budget tablet", "https://via.placeholder.com/300", "Tablet 3", 200.0, 20 },
                    { 14, 1, "Tablet for students", "https://via.placeholder.com/300", "Tablet 4", 250.0, 18 },
                    { 15, 1, "Tablet for gaming", "https://via.placeholder.com/300", "Tablet 5", 450.0, 9 },
                    { 16, 1, "Wireless headphones", "https://via.placeholder.com/300", "Headphones 1", 100.0, 50 },
                    { 17, 1, "Noise cancelling", "https://via.placeholder.com/300", "Headphones 2", 150.0, 35 },
                    { 18, 1, "Gaming headset", "https://via.placeholder.com/300", "Headphones 3", 120.0, 28 },
                    { 19, 1, "Studio headphones", "https://via.placeholder.com/300", "Headphones 4", 200.0, 12 },
                    { 20, 1, "Budget headphones", "https://via.placeholder.com/300", "Headphones 5", 50.0, 60 },
                    { 41, 2, "Cotton T-Shirt", "https://via.placeholder.com/300", "T-Shirt 1", 20.0, 100 },
                    { 42, 2, "Slim fit T-Shirt", "https://via.placeholder.com/300", "T-Shirt 2", 22.0, 90 },
                    { 43, 2, "Sport T-Shirt", "https://via.placeholder.com/300", "T-Shirt 3", 25.0, 80 },
                    { 44, 2, "Oversized T-Shirt", "https://via.placeholder.com/300", "T-Shirt 4", 30.0, 70 },
                    { 45, 2, "Premium T-Shirt", "https://via.placeholder.com/300", "T-Shirt 5", 35.0, 60 },
                    { 46, 2, "Blue jeans", "https://via.placeholder.com/300", "Jeans 1", 50.0, 40 },
                    { 47, 2, "Black jeans", "https://via.placeholder.com/300", "Jeans 2", 55.0, 35 },
                    { 48, 2, "Slim jeans", "https://via.placeholder.com/300", "Jeans 3", 60.0, 30 },
                    { 49, 2, "Ripped jeans", "https://via.placeholder.com/300", "Jeans 4", 65.0, 25 },
                    { 50, 2, "Classic jeans", "https://via.placeholder.com/300", "Jeans 5", 45.0, 50 },
                    { 71, 3, "Luxury watch", "https://via.placeholder.com/300", "Watch 1", 200.0, 15 },
                    { 72, 3, "Sport watch", "https://via.placeholder.com/300", "Watch 2", 150.0, 20 },
                    { 73, 3, "Smart watch", "https://via.placeholder.com/300", "Watch 3", 250.0, 18 },
                    { 74, 3, "Classic watch", "https://via.placeholder.com/300", "Watch 4", 180.0, 12 },
                    { 75, 3, "Budget watch", "https://via.placeholder.com/300", "Watch 5", 100.0, 30 }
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

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
