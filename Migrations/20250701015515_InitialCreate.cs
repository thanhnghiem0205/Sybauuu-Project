using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    VersionsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ColorsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "ImageUrl", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "Các loại điện thoại di động", null, true, "Điện thoại" },
                    { 2, "Máy tính xách tay", null, true, "Laptop" },
                    { 3, "Máy tính bảng", null, true, "Tablet" },
                    { 4, "Phụ kiện điện tử", null, true, "Phụ kiện" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "ColorsJson", "CreatedDate", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock", "VersionsJson" },
                values: new object[,]
                {
                    { 1, 1, "[\"Đen\", \"Trắng\", \"Vàng\"]", new DateTime(2025, 7, 1, 8, 55, 15, 193, DateTimeKind.Local).AddTicks(8104), "iPhone 15 Pro Max với chip A17 Pro mạnh mẽ", "/Hinhanh/sp1.jpg", true, "iPhone 15 Pro Max", 29990000m, 50, "[\"128GB\", \"256GB\", \"512GB\"]" },
                    { 2, 1, "[\"Xanh\", \"Tím\"]", new DateTime(2025, 7, 1, 8, 55, 15, 193, DateTimeKind.Local).AddTicks(8108), "Samsung Galaxy S24 với camera AI tiên tiến", "/Hinhanh/sp2.jpg", true, "Samsung Galaxy S24", 22990000m, 30, "[\"128GB\", \"256GB\"]" },
                    { 3, 2, "[\"Bạc\", \"Xám\"]", new DateTime(2025, 7, 1, 8, 55, 15, 193, DateTimeKind.Local).AddTicks(8111), "MacBook Air với chip M2 hiệu suất cao", "/Hinhanh/sp3.jpg", true, "MacBook Air M2", 25990000m, 25, "[\"256GB\", \"512GB\"]" },
                    { 4, 3, "[\"Xám\", \"Bạc\"]", new DateTime(2025, 7, 1, 8, 55, 15, 193, DateTimeKind.Local).AddTicks(8114), "iPad thế hệ 9 với màn hình Retina", "/Hinhanh/sp4.jpg", true, "iPad Gen 9", 7990000m, 40, "[\"64GB\", \"256GB\"]" },
                    { 5, 3, "[\"Bạc\", \"Vàng\", \"Xanh\", \"Hồng\"]", new DateTime(2025, 7, 1, 8, 55, 15, 193, DateTimeKind.Local).AddTicks(8117), "iPad mới nhất với chip A16", "/Hinhanh/sp5.jpg", true, "iPad A16 Wifi 256GB 2025", 11390000m, 35, "[\"A16 Wifi 128GB\", \"A16 Wifi 256GB\", \"A16 Wifi 512GB\"]" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
