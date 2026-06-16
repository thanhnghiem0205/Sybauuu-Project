using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class TenMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietDonHangs_Products_ProductId",
                table: "ChiTietDonHangs");

            migrationBuilder.DropForeignKey(
                name: "FK_DonHangs_NguoiDungs_NguoiDungId",
                table: "DonHangs");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Products",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 1,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 3, 8, 5, 46, 263, DateTimeKind.Local).AddTicks(1679));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 2,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 5, 8, 5, 46, 263, DateTimeKind.Local).AddTicks(1690));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 3,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 6, 8, 5, 46, 263, DateTimeKind.Local).AddTicks(1693));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 4,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 7, 8, 5, 46, 263, DateTimeKind.Local).AddTicks(1697));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 8, 8, 5, 46, 263, DateTimeKind.Local).AddTicks(1619));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 8, 8, 5, 46, 263, DateTimeKind.Local).AddTicks(1625));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 8, 8, 5, 46, 263, DateTimeKind.Local).AddTicks(1630));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 8, 8, 5, 46, 263, DateTimeKind.Local).AddTicks(1634));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 8, 8, 5, 46, 263, DateTimeKind.Local).AddTicks(1638));

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietDonHangs_Products_ProductId",
                table: "ChiTietDonHangs",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DonHangs_NguoiDungs_NguoiDungId",
                table: "DonHangs",
                column: "NguoiDungId",
                principalTable: "NguoiDungs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietDonHangs_Products_ProductId",
                table: "ChiTietDonHangs");

            migrationBuilder.DropForeignKey(
                name: "FK_DonHangs_NguoiDungs_NguoiDungId",
                table: "DonHangs");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Products",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 1,
                column: "NgayDanhGia",
                value: new DateTime(2025, 7, 26, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(776));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 2,
                column: "NgayDanhGia",
                value: new DateTime(2025, 7, 28, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(785));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 3,
                column: "NgayDanhGia",
                value: new DateTime(2025, 7, 29, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(787));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 4,
                column: "NgayDanhGia",
                value: new DateTime(2025, 7, 30, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(789));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 31, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(740));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 31, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(743));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 31, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(746));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 31, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(749));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 31, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(751));

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietDonHangs_Products_ProductId",
                table: "ChiTietDonHangs",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DonHangs_NguoiDungs_NguoiDungId",
                table: "DonHangs",
                column: "NguoiDungId",
                principalTable: "NguoiDungs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Categories_CategoryId",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
