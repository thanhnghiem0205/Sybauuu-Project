using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Project.Migrations
{
    /// <inheritdoc />
    public partial class AddDanhGiaSanPhamTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DanhGiaSanPhams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    NguoiDungId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SoSao = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NgayDanhGia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaMua = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhGiaSanPhams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanhGiaSanPhams_NguoiDungs_NguoiDungId",
                        column: x => x.NguoiDungId,
                        principalTable: "NguoiDungs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGiaSanPhams_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "DanhGiaSanPhams",
                columns: new[] { "Id", "DaMua", "IsActive", "NgayDanhGia", "NguoiDungId", "NoiDung", "ProductId", "SoSao" },
                values: new object[,]
                {
                    { 1, true, true, new DateTime(2025, 7, 26, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(776), "user-seed-id-001", "Sản phẩm chất lượng tốt, giao hàng nhanh chóng. Rất hài lòng với trải nghiệm mua sắm!", 1, 5 },
                    { 2, true, true, new DateTime(2025, 7, 28, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(785), "admin-seed-id-001", "iPhone 15 Pro Max rất đẹp, camera chất lượng cao. Giá hơi cao nhưng xứng đáng!", 1, 4 },
                    { 3, true, true, new DateTime(2025, 7, 29, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(787), "user-seed-id-001", "Samsung Galaxy S24 tuyệt vời, màn hình đẹp, pin trâu. Rất hài lòng!", 2, 5 },
                    { 4, true, true, new DateTime(2025, 7, 30, 22, 45, 54, 938, DateTimeKind.Local).AddTicks(789), "admin-seed-id-001", "MacBook Air M2 mượt mà, thiết kế đẹp, hiệu suất cao. Perfect cho công việc!", 3, 5 }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaSanPhams_NguoiDungId",
                table: "DanhGiaSanPhams",
                column: "NguoiDungId");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGiaSanPhams_ProductId",
                table: "DanhGiaSanPhams",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DanhGiaSanPhams");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 19, 38, 14, 612, DateTimeKind.Local).AddTicks(4524));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 19, 38, 14, 612, DateTimeKind.Local).AddTicks(4530));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 19, 38, 14, 612, DateTimeKind.Local).AddTicks(4632));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 19, 38, 14, 612, DateTimeKind.Local).AddTicks(4637));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2025, 7, 30, 19, 38, 14, 612, DateTimeKind.Local).AddTicks(4641));
        }
    }
}
