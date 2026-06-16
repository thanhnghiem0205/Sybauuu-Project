using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class RemoveEmailPhoneVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailVerificationExpiry",
                table: "NguoiDungs");

            migrationBuilder.DropColumn(
                name: "EmailVerificationToken",
                table: "NguoiDungs");

            migrationBuilder.DropColumn(
                name: "EmailXacThuc",
                table: "NguoiDungs");

            migrationBuilder.DropColumn(
                name: "PhoneVerificationCode",
                table: "NguoiDungs");

            migrationBuilder.DropColumn(
                name: "PhoneVerificationExpiry",
                table: "NguoiDungs");

            migrationBuilder.DropColumn(
                name: "SoDienThoaiXacThuc",
                table: "NguoiDungs");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 17, 41, 44, 471, DateTimeKind.Local).AddTicks(9976));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 17, 41, 44, 471, DateTimeKind.Local).AddTicks(9981));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 17, 41, 44, 471, DateTimeKind.Local).AddTicks(9984));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 17, 41, 44, 471, DateTimeKind.Local).AddTicks(9987));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 17, 41, 44, 471, DateTimeKind.Local).AddTicks(9989));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EmailVerificationExpiry",
                table: "NguoiDungs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailVerificationToken",
                table: "NguoiDungs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EmailXacThuc",
                table: "NguoiDungs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PhoneVerificationCode",
                table: "NguoiDungs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PhoneVerificationExpiry",
                table: "NguoiDungs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SoDienThoaiXacThuc",
                table: "NguoiDungs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "NguoiDungs",
                keyColumn: "Id",
                keyValue: "admin-seed-id-001",
                columns: new[] { "EmailVerificationExpiry", "EmailVerificationToken", "EmailXacThuc", "PhoneVerificationCode", "PhoneVerificationExpiry", "SoDienThoaiXacThuc" },
                values: new object[] { null, null, false, null, null, false });

            migrationBuilder.UpdateData(
                table: "NguoiDungs",
                keyColumn: "Id",
                keyValue: "user-seed-id-001",
                columns: new[] { "EmailVerificationExpiry", "EmailVerificationToken", "EmailXacThuc", "PhoneVerificationCode", "PhoneVerificationExpiry", "SoDienThoaiXacThuc" },
                values: new object[] { null, null, false, null, null, false });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 16, 36, 13, 813, DateTimeKind.Local).AddTicks(6374));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 16, 36, 13, 813, DateTimeKind.Local).AddTicks(6385));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 16, 36, 13, 813, DateTimeKind.Local).AddTicks(6394));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 16, 36, 13, 813, DateTimeKind.Local).AddTicks(6402));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 16, 36, 13, 813, DateTimeKind.Local).AddTicks(6410));
        }
    }
}
