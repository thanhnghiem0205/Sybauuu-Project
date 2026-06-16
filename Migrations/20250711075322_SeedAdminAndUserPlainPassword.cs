using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminAndUserPlainPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Xóa toàn bộ tài khoản cũ
            migrationBuilder.Sql("DELETE FROM NguoiDungs");

            // Seed lại tài khoản mới với mật khẩu plain text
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
                value: new DateTime(2025, 7, 11, 14, 53, 22, 418, DateTimeKind.Local).AddTicks(9482));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 11, 14, 53, 22, 418, DateTimeKind.Local).AddTicks(9488));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 11, 14, 53, 22, 418, DateTimeKind.Local).AddTicks(9493));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 11, 14, 53, 22, 418, DateTimeKind.Local).AddTicks(9496));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 11, 14, 53, 22, 418, DateTimeKind.Local).AddTicks(9500));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM NguoiDungs");
        }
    }
}
