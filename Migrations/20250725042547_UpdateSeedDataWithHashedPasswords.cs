using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedDataWithHashedPasswords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Update existing admin account with hashed password
            migrationBuilder.Sql(@"
                UPDATE NguoiDungs 
                SET MatKhau = '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9',
                    SoDienThoai = '0888888888',
                    DiaChi = 'Hufit 2'
                WHERE Id = 'admin-seed-id-001'");

            // Update existing user account with hashed password  
            migrationBuilder.Sql(@"
                UPDATE NguoiDungs 
                SET MatKhau = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92',
                    SoDienThoai = '0888888888',
                    DiaChi = 'Hufit 2'
                WHERE Id = 'user-seed-id-001'");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 11, 25, 46, 984, DateTimeKind.Local).AddTicks(4578));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 11, 25, 46, 984, DateTimeKind.Local).AddTicks(4582));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 11, 25, 46, 984, DateTimeKind.Local).AddTicks(4585));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 11, 25, 46, 984, DateTimeKind.Local).AddTicks(4588));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 11, 25, 46, 984, DateTimeKind.Local).AddTicks(4591));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revert to plain text passwords
            migrationBuilder.Sql(@"
                UPDATE NguoiDungs 
                SET MatKhau = 'admin123',
                    SoDienThoai = '',
                    DiaChi = ''
                WHERE Id = 'admin-seed-id-001'");

            migrationBuilder.Sql(@"
                UPDATE NguoiDungs 
                SET MatKhau = '123456',
                    SoDienThoai = '',
                    DiaChi = ''
                WHERE Id = 'user-seed-id-001'");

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
    }
}
