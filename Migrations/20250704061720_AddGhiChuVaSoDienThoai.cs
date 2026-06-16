using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class AddGhiChuVaSoDienThoai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietDonHangs_Products_SanPhamId",
                table: "ChiTietDonHangs");

            migrationBuilder.RenameColumn(
                name: "MaDonHang",
                table: "DonHangs",
                newName: "SoDienThoai");

            migrationBuilder.RenameColumn(
                name: "SanPhamId",
                table: "ChiTietDonHangs",
                newName: "ProductId");

            migrationBuilder.RenameColumn(
                name: "DonGia",
                table: "ChiTietDonHangs",
                newName: "GiaBan");

            migrationBuilder.RenameIndex(
                name: "IX_ChiTietDonHangs_SanPhamId",
                table: "ChiTietDonHangs",
                newName: "IX_ChiTietDonHangs_ProductId");

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "DonHangs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 4, 13, 17, 19, 839, DateTimeKind.Local).AddTicks(4516));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 4, 13, 17, 19, 839, DateTimeKind.Local).AddTicks(4520));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 4, 13, 17, 19, 839, DateTimeKind.Local).AddTicks(4522));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 4, 13, 17, 19, 839, DateTimeKind.Local).AddTicks(4524));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 4, 13, 17, 19, 839, DateTimeKind.Local).AddTicks(4526));

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietDonHangs_Products_ProductId",
                table: "ChiTietDonHangs",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietDonHangs_Products_ProductId",
                table: "ChiTietDonHangs");

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "DonHangs");

            migrationBuilder.RenameColumn(
                name: "SoDienThoai",
                table: "DonHangs",
                newName: "MaDonHang");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "ChiTietDonHangs",
                newName: "SanPhamId");

            migrationBuilder.RenameColumn(
                name: "GiaBan",
                table: "ChiTietDonHangs",
                newName: "DonGia");

            migrationBuilder.RenameIndex(
                name: "IX_ChiTietDonHangs_ProductId",
                table: "ChiTietDonHangs",
                newName: "IX_ChiTietDonHangs_SanPhamId");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 2, 11, 8, 3, 637, DateTimeKind.Local).AddTicks(6259));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 2, 11, 8, 3, 637, DateTimeKind.Local).AddTicks(6265));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 2, 11, 8, 3, 637, DateTimeKind.Local).AddTicks(6267));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 2, 11, 8, 3, 637, DateTimeKind.Local).AddTicks(6270));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 2, 11, 8, 3, 637, DateTimeKind.Local).AddTicks(6272));

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietDonHangs_Products_SanPhamId",
                table: "ChiTietDonHangs",
                column: "SanPhamId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
