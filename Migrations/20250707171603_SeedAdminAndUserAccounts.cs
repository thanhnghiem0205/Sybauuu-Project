using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminAndUserAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "NguoiDungs",
                columns: new[] { "Id", "DiaChi", "Email", "HoTen", "LaAdmin", "MatKhau", "SoDienThoai" },
                values: new object[,]
                {
                    { "admin-seed-id-001", "", "bang@gmail.com", "Admin Bang", true, "admin123", "" },
                    { "user-seed-id-001", "", "baobuwin@gmail.com", "User BaoBuwin", false, "123456", "" }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 8, 0, 16, 3, 164, DateTimeKind.Local).AddTicks(579));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 8, 0, 16, 3, 164, DateTimeKind.Local).AddTicks(585));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 8, 0, 16, 3, 164, DateTimeKind.Local).AddTicks(589));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 8, 0, 16, 3, 164, DateTimeKind.Local).AddTicks(593));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 8, 0, 16, 3, 164, DateTimeKind.Local).AddTicks(597));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "NguoiDungs",
                keyColumn: "Id",
                keyValue: "admin-seed-id-001");

            migrationBuilder.DeleteData(
                table: "NguoiDungs",
                keyColumn: "Id",
                keyValue: "user-seed-id-001");

            migrationBuilder.DeleteData(
                table: "NguoiDungs",
                keyColumn: "Id",
                keyValue: "admin-seed-id-002");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 4, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(3695));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 4, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(3698));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 4, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(3700));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 4, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(3702));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 4, 16, 37, 7, 32, DateTimeKind.Local).AddTicks(3704));
        }
    }
}
