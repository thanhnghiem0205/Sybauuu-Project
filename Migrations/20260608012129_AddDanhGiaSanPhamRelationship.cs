using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class AddDanhGiaSanPhamRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaSanPhams_NguoiDungs_NguoiDungId",
                table: "DanhGiaSanPhams");

            migrationBuilder.AlterColumn<string>(
                name: "NguoiDungId",
                table: "GioHangs",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 1,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 3, 8, 21, 28, 438, DateTimeKind.Local).AddTicks(5334));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 2,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 5, 8, 21, 28, 438, DateTimeKind.Local).AddTicks(5350));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 3,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 6, 8, 21, 28, 438, DateTimeKind.Local).AddTicks(5356));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 4,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 7, 8, 21, 28, 438, DateTimeKind.Local).AddTicks(5362));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 8, 8, 21, 28, 438, DateTimeKind.Local).AddTicks(5243));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 8, 8, 21, 28, 438, DateTimeKind.Local).AddTicks(5252));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 8, 8, 21, 28, 438, DateTimeKind.Local).AddTicks(5260));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 8, 8, 21, 28, 438, DateTimeKind.Local).AddTicks(5267));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 8, 8, 21, 28, 438, DateTimeKind.Local).AddTicks(5275));

            migrationBuilder.CreateIndex(
                name: "IX_GioHangs_NguoiDungId",
                table: "GioHangs",
                column: "NguoiDungId");

            migrationBuilder.AddForeignKey(
                name: "FK_DanhGiaSanPhams_NguoiDungs_NguoiDungId",
                table: "DanhGiaSanPhams",
                column: "NguoiDungId",
                principalTable: "NguoiDungs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GioHangs_NguoiDungs_NguoiDungId",
                table: "GioHangs",
                column: "NguoiDungId",
                principalTable: "NguoiDungs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DanhGiaSanPhams_NguoiDungs_NguoiDungId",
                table: "DanhGiaSanPhams");

            migrationBuilder.DropForeignKey(
                name: "FK_GioHangs_NguoiDungs_NguoiDungId",
                table: "GioHangs");

            migrationBuilder.DropIndex(
                name: "IX_GioHangs_NguoiDungId",
                table: "GioHangs");

            migrationBuilder.AlterColumn<string>(
                name: "NguoiDungId",
                table: "GioHangs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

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
                name: "FK_DanhGiaSanPhams_NguoiDungs_NguoiDungId",
                table: "DanhGiaSanPhams",
                column: "NguoiDungId",
                principalTable: "NguoiDungs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
