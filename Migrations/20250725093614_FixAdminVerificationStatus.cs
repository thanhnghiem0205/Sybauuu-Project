using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class FixAdminVerificationStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Fix admin verification status
            migrationBuilder.Sql(@"
                UPDATE [NguoiDungs] 
                SET [EmailXacThuc] = 1, [SoDienThoaiXacThuc] = 1 
                WHERE [Id] = 'admin-seed-id-001' AND [LaAdmin] = 1
            ");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback admin verification status
            migrationBuilder.Sql(@"
                UPDATE [NguoiDungs] 
                SET [EmailXacThuc] = 0, [SoDienThoaiXacThuc] = 0 
                WHERE [Id] = 'admin-seed-id-001' AND [LaAdmin] = 1
            ");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 16, 17, 54, 775, DateTimeKind.Local).AddTicks(6254));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 16, 17, 54, 775, DateTimeKind.Local).AddTicks(6260));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 16, 17, 54, 775, DateTimeKind.Local).AddTicks(6264));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 16, 17, 54, 775, DateTimeKind.Local).AddTicks(6267));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 25, 16, 17, 54, 775, DateTimeKind.Local).AddTicks(6271));
        }
    }
}
