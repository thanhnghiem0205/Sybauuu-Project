using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class AddResetPasswordFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResetCode",
                table: "NguoiDungs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResetCodeExpiry",
                table: "NguoiDungs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 1,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 11, 14, 53, 13, 179, DateTimeKind.Local).AddTicks(8971));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 2,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 13, 14, 53, 13, 179, DateTimeKind.Local).AddTicks(8977));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 3,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 14, 14, 53, 13, 179, DateTimeKind.Local).AddTicks(8980));

            migrationBuilder.UpdateData(
                table: "DanhGiaSanPhams",
                keyColumn: "Id",
                keyValue: 4,
                column: "NgayDanhGia",
                value: new DateTime(2026, 6, 15, 14, 53, 13, 179, DateTimeKind.Local).AddTicks(8982));

            migrationBuilder.UpdateData(
                table: "NguoiDungs",
                keyColumn: "Id",
                keyValue: "admin-seed-id-001",
                columns: new[] { "ResetCode", "ResetCodeExpiry" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "NguoiDungs",
                keyColumn: "Id",
                keyValue: "user-seed-id-001",
                columns: new[] { "ResetCode", "ResetCodeExpiry" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 16, 14, 53, 13, 179, DateTimeKind.Local).AddTicks(8935));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 16, 14, 53, 13, 179, DateTimeKind.Local).AddTicks(8939));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 16, 14, 53, 13, 179, DateTimeKind.Local).AddTicks(8942));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 16, 14, 53, 13, 179, DateTimeKind.Local).AddTicks(8945));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 6, 16, 14, 53, 13, 179, DateTimeKind.Local).AddTicks(8948));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResetCode",
                table: "NguoiDungs");

            migrationBuilder.DropColumn(
                name: "ResetCodeExpiry",
                table: "NguoiDungs");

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
        }
    }
}
