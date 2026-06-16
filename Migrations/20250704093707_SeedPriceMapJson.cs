using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class SeedPriceMapJson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ColorsJson", "CreatedDate", "PriceMapJson", "VersionsJson" },
                values: new object[] { "[\"Đen\",\"Trắng\",\"Vàng\"]", new DateTime(2025, 7, 4, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(3695), "{\"128GB-Đen\":29990000,\"128GB-Trắng\":30990000,\"128GB-Vàng\":31990000,\"256GB-Đen\":32990000,\"256GB-Trắng\":33990000,\"256GB-Vàng\":34990000,\"512GB-Đen\":37990000,\"512GB-Trắng\":38990000,\"512GB-Vàng\":39990000}", "[\"128GB\",\"256GB\",\"512GB\"]" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ColorsJson", "CreatedDate", "PriceMapJson", "VersionsJson" },
                values: new object[] { "[\"Xanh\",\"Tím\"]", new DateTime(2025, 7, 4, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(3698), "{\"128GB-Xanh\":22990000,\"128GB-Tím\":23290000,\"256GB-Xanh\":24990000,\"256GB-Tím\":25290000}", "[\"128GB\",\"256GB\"]" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ColorsJson", "CreatedDate", "PriceMapJson", "VersionsJson" },
                values: new object[] { "[\"Bạc\",\"Xám\"]", new DateTime(2025, 7, 4, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(3700), "{\"256GB-Bạc\":25990000,\"256GB-Xám\":26290000,\"512GB-Bạc\":28990000,\"512GB-Xám\":29290000}", "[\"256GB\",\"512GB\"]" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ColorsJson", "CreatedDate", "PriceMapJson", "VersionsJson" },
                values: new object[] { "[\"Xám\",\"Bạc\"]", new DateTime(2025, 7, 4, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(3702), "{\"64GB-Xám\":7990000,\"64GB-Bạc\":8190000,\"256GB-Xám\":10990000,\"256GB-Bạc\":11190000}", "[\"64GB\",\"256GB\"]" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ColorsJson", "CreatedDate", "PriceMapJson", "VersionsJson" },
                values: new object[] { "[\"Bạc\",\"Vàng\",\"Xanh\",\"Hồng\"]", new DateTime(2025, 7, 4, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(3704), "{\"A16 Wifi 128GB-Bạc\":9390000,\"A16 Wifi 128GB-Vàng\":9590000,\"A16 Wifi 256GB-Bạc\":11390000,\"A16 Wifi 256GB-Vàng\":11590000,\"A16 Wifi 512GB-Bạc\":13390000,\"A16 Wifi 512GB-Vàng\":13590000}", "[\"A16 Wifi 128GB\",\"A16 Wifi 256GB\",\"A16 Wifi 512GB\"]" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ColorsJson", "CreatedDate", "PriceMapJson", "VersionsJson" },
                values: new object[] { "[\"Đen\", \"Trắng\", \"Vàng\"]", new DateTime(2025, 7, 4, 16, 28, 7, 458, DateTimeKind.Local).AddTicks(8780), null, "[\"128GB\", \"256GB\", \"512GB\"]" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ColorsJson", "CreatedDate", "PriceMapJson", "VersionsJson" },
                values: new object[] { "[\"Xanh\", \"Tím\"]", new DateTime(2025, 7, 4, 16, 28, 7, 458, DateTimeKind.Local).AddTicks(8784), null, "[\"128GB\", \"256GB\"]" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ColorsJson", "CreatedDate", "PriceMapJson", "VersionsJson" },
                values: new object[] { "[\"Bạc\", \"Xám\"]", new DateTime(2025, 7, 4, 16, 28, 7, 458, DateTimeKind.Local).AddTicks(8786), null, "[\"256GB\", \"512GB\"]" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ColorsJson", "CreatedDate", "PriceMapJson", "VersionsJson" },
                values: new object[] { "[\"Xám\", \"Bạc\"]", new DateTime(2025, 7, 4, 16, 28, 7, 458, DateTimeKind.Local).AddTicks(8788), null, "[\"64GB\", \"256GB\"]" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ColorsJson", "CreatedDate", "PriceMapJson", "VersionsJson" },
                values: new object[] { "[\"Bạc\", \"Vàng\", \"Xanh\", \"Hồng\"]", new DateTime(2025, 7, 4, 16, 28, 7, 458, DateTimeKind.Local).AddTicks(8790), null, "[\"A16 Wifi 128GB\", \"A16 Wifi 256GB\", \"A16 Wifi 512GB\"]" });
        }
    }
}
