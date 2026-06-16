using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class FixSeedDataActiveStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Ensure seed data exists and has correct IsActive status
            migrationBuilder.Sql(@"
                -- Insert or update Admin account
                IF NOT EXISTS (SELECT 1 FROM NguoiDungs WHERE Id = 'admin-seed-id-001')
                BEGIN
                    INSERT INTO NguoiDungs (Id, HoTen, Email, MatKhau, SoDienThoai, DiaChi, LaAdmin, IsActive)
                    VALUES ('admin-seed-id-001', 'Admin Bang', 'bang@gmail.com', 
                           '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9',
                           '0888888888', 'Hufit 2', 1, 1)
                END
                ELSE
                BEGIN
                    UPDATE NguoiDungs 
                    SET IsActive = 1, HoTen = 'Admin Bang', Email = 'bang@gmail.com',
                        SoDienThoai = '0888888888', DiaChi = 'Hufit 2'
                    WHERE Id = 'admin-seed-id-001'
                END
                
                -- Insert or update User account  
                IF NOT EXISTS (SELECT 1 FROM NguoiDungs WHERE Id = 'user-seed-id-001')
                BEGIN
                    INSERT INTO NguoiDungs (Id, HoTen, Email, MatKhau, SoDienThoai, DiaChi, LaAdmin, IsActive)
                    VALUES ('user-seed-id-001', 'baobuwin', 'baobuwin@gmail.com',
                           '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92',
                           '0777777777', 'tiếm net 369', 0, 1)
                END
                ELSE
                BEGIN
                    UPDATE NguoiDungs 
                    SET IsActive = 1, HoTen = 'baobuwin', Email = 'baobuwin@gmail.com',
                        SoDienThoai = '0777777777', DiaChi = 'tiếm net 369'
                    WHERE Id = 'user-seed-id-001'
                END

                -- Add one more test user for testing deactivation
                IF NOT EXISTS (SELECT 1 FROM NguoiDungs WHERE Id = 'test-user-001')
                BEGIN
                    INSERT INTO NguoiDungs (Id, HoTen, Email, MatKhau, SoDienThoai, DiaChi, LaAdmin, IsActive)
                    VALUES ('test-user-001', 'tester', 'matrayitwo@gmail.com',
                           'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855',
                           '0987122341', 'Không có nhà', 0, 0)
                END
            ");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 19, 15, 28, 625, DateTimeKind.Local).AddTicks(7200));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 19, 15, 28, 625, DateTimeKind.Local).AddTicks(7209));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 19, 15, 28, 625, DateTimeKind.Local).AddTicks(7214));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 19, 15, 28, 625, DateTimeKind.Local).AddTicks(7218));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 19, 15, 28, 625, DateTimeKind.Local).AddTicks(7223));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 18, 23, 53, 579, DateTimeKind.Local).AddTicks(8598));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 18, 23, 53, 579, DateTimeKind.Local).AddTicks(8610));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 18, 23, 53, 579, DateTimeKind.Local).AddTicks(8614));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 18, 23, 53, 579, DateTimeKind.Local).AddTicks(8616));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 18, 23, 53, 579, DateTimeKind.Local).AddTicks(8619));
        }
    }
}
