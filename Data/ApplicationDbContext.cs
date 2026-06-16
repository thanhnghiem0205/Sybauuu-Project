using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; } = default!;
        public DbSet<Category> Categories { get; set; } = default!;
        public DbSet<DonHang> DonHangs { get; set; } = default!;
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; } = default!;
        public DbSet<GioHang> GioHangs { get; set; } = default!;
        public DbSet<NguoiDung> NguoiDungs { get; set; } = default!;
        public DbSet<DanhGiaSanPham> DanhGiaSanPhams { get; set; } = default!;

        /* ───────────────────────────────────────── */
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            /* ---------- 1. Category seed ---------- */
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Điện thoại", Description = "Các loại điện thoại di động" },
                new Category { Id = 2, Name = "Laptop", Description = "Máy tính xách tay" },
                new Category { Id = 3, Name = "Tablet", Description = "Máy tính bảng" },
                new Category { Id = 4, Name = "Phụ kiện", Description = "Phụ kiện điện tử" }
            );

            /* ---------- 2. NguoiDung seed with hashed passwords ---------- */
            modelBuilder.Entity<NguoiDung>().HasData(
                new NguoiDung
                {
                    Id = "admin-seed-id-001",
                    HoTen = "Admin Bang",
                    Email = "bang@gmail.com",
                    MatKhau = HashPassword("admin123"), // Hashed password
                    SoDienThoai = "0888888888",
                    DiaChi = "Hufit 2",
                    LaAdmin = true
                },
                new NguoiDung
                {
                    Id = "user-seed-id-001",
                    HoTen = "BaoBuwin",
                    Email = "baobuwin@gmail.com",
                    MatKhau = HashPassword("123456"), // Hashed password
                    SoDienThoai = "0888888888",
                    DiaChi = "Hufit 2",
                    LaAdmin = false
                }
            );

            /* ---------- 3. Product seed (có PriceMapJson) ---------- */
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "iPhone 15 Pro Max",
                    Description = "iPhone 15 Pro Max với chip A17 Pro mạnh mẽ",
                    ImageUrl = "/Hinhanh/sp1.jpg",
                    Price = 29990000M,                 // giá gốc (có thể dùng làm mặc định)
                    Stock = 50,
                    CategoryId = 1,
                    VersionsJson = "[\"128GB\",\"256GB\",\"512GB\"]",
                    ColorsJson = "[\"Đen\",\"Trắng\",\"Vàng\"]",
                    /* 128GB / 256GB / 512GB  ×  3 màu */
                    PriceMapJson = "{\"128GB-Đen\":29990000,\"128GB-Trắng\":30990000,\"128GB-Vàng\":31990000," +
                                  "\"256GB-Đen\":32990000,\"256GB-Trắng\":33990000,\"256GB-Vàng\":34990000," +
                                  "\"512GB-Đen\":37990000,\"512GB-Trắng\":38990000,\"512GB-Vàng\":39990000}",
                    CreatedDate = DateTime.Now,
                    IsActive = true
                },
                new Product
                {
                    Id = 2,
                    Name = "Samsung Galaxy S24",
                    Description = "Samsung Galaxy S24 với camera AI tiên tiến",
                    ImageUrl = "/Hinhanh/sp2.jpg",
                    Price = 22990000M,
                    Stock = 30,
                    CategoryId = 1,
                    VersionsJson = "[\"128GB\",\"256GB\"]",
                    ColorsJson = "[\"Xanh\",\"Tím\"]",
                    PriceMapJson = "{\"128GB-Xanh\":22990000,\"128GB-Tím\":23290000," +
                                  "\"256GB-Xanh\":24990000,\"256GB-Tím\":25290000}",
                    CreatedDate = DateTime.Now,
                    IsActive = true
                },
                new Product
                {
                    Id = 3,
                    Name = "MacBook Air M2",
                    Description = "MacBook Air với chip M2 hiệu suất cao",
                    ImageUrl = "/Hinhanh/sp3.jpg",
                    Price = 25990000M,
                    Stock = 25,
                    CategoryId = 2,
                    VersionsJson = "[\"256GB\",\"512GB\"]",
                    ColorsJson = "[\"Bạc\",\"Xám\"]",
                    PriceMapJson = "{\"256GB-Bạc\":25990000,\"256GB-Xám\":26290000," +
                                  "\"512GB-Bạc\":28990000,\"512GB-Xám\":29290000}",
                    CreatedDate = DateTime.Now,
                    IsActive = true
                },
                new Product
                {
                    Id = 4,
                    Name = "iPad Gen 9",
                    Description = "iPad thế hệ 9 với màn hình Retina",
                    ImageUrl = "/Hinhanh/sp4.jpg",
                    Price = 7990000M,
                    Stock = 40,
                    CategoryId = 3,
                    VersionsJson = "[\"64GB\",\"256GB\"]",
                    ColorsJson = "[\"Xám\",\"Bạc\"]",
                    PriceMapJson = "{\"64GB-Xám\":7990000,\"64GB-Bạc\":8190000," +
                                  "\"256GB-Xám\":10990000,\"256GB-Bạc\":11190000}",
                    CreatedDate = DateTime.Now,
                    IsActive = true
                },
                new Product
                {
                    Id = 5,
                    Name = "iPad A16 Wifi 256GB 2025",
                    Description = "iPad mới nhất với chip A16",
                    ImageUrl = "/Hinhanh/sp5.jpg",
                    Price = 11390000M,
                    Stock = 35,
                    CategoryId = 3,
                    VersionsJson = "[\"A16 Wifi 128GB\",\"A16 Wifi 256GB\",\"A16 Wifi 512GB\"]",
                    ColorsJson = "[\"Bạc\",\"Vàng\",\"Xanh\",\"Hồng\"]",
                    PriceMapJson = "{\"A16 Wifi 128GB-Bạc\":9390000,\"A16 Wifi 128GB-Vàng\":9590000," +
                                  "\"A16 Wifi 256GB-Bạc\":11390000,\"A16 Wifi 256GB-Vàng\":11590000," +
                                  "\"A16 Wifi 512GB-Bạc\":13390000,\"A16 Wifi 512GB-Vàng\":13590000}",
                    CreatedDate = DateTime.Now,
                    IsActive = true
                }
            );

            /* ---------- 4. DanhGiaSanPham seed ---------- */
            modelBuilder.Entity<DanhGiaSanPham>().HasData(
                new DanhGiaSanPham
                {
                    Id = 1,
                    ProductId = 1,
                    NguoiDungId = "user-seed-id-001",
                    SoSao = 5,
                    NoiDung = "Sản phẩm chất lượng tốt, giao hàng nhanh chóng. Rất hài lòng với trải nghiệm mua sắm!",
                    NgayDanhGia = DateTime.Now.AddDays(-5),
                    DaMua = true,
                    IsActive = true
                },
                new DanhGiaSanPham
                {
                    Id = 2,
                    ProductId = 1,
                    NguoiDungId = "admin-seed-id-001",
                    SoSao = 4,
                    NoiDung = "iPhone 15 Pro Max rất đẹp, camera chất lượng cao. Giá hơi cao nhưng xứng đáng!",
                    NgayDanhGia = DateTime.Now.AddDays(-3),
                    DaMua = true,
                    IsActive = true
                },
                new DanhGiaSanPham
                {
                    Id = 3,
                    ProductId = 2,
                    NguoiDungId = "user-seed-id-001",
                    SoSao = 5,
                    NoiDung = "Samsung Galaxy S24 tuyệt vời, màn hình đẹp, pin trâu. Rất hài lòng!",
                    NgayDanhGia = DateTime.Now.AddDays(-2),
                    DaMua = true,
                    IsActive = true
                },
                new DanhGiaSanPham
                {
                    Id = 4,
                    ProductId = 3,
                    NguoiDungId = "admin-seed-id-001",
                    SoSao = 5,
                    NoiDung = "MacBook Air M2 mượt mà, thiết kế đẹp, hiệu suất cao. Perfect cho công việc!",
                    NgayDanhGia = DateTime.Now.AddDays(-1),
                    DaMua = true,
                    IsActive = true
                }
            );
            // DonHang - ChiTietDonHang
            modelBuilder.Entity<ChiTietDonHang>()
                .HasOne(ct => ct.DonHang)
                .WithMany(dh => dh.ChiTietDonHangs)
                .HasForeignKey(ct => ct.DonHangId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product - ChiTietDonHang
            modelBuilder.Entity<ChiTietDonHang>()
                .HasOne(ct => ct.Product)
                .WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(ct => ct.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // NguoiDung - DonHang
            modelBuilder.Entity<DonHang>()
                .HasOne(dh => dh.NguoiDung)
                .WithMany(nd => nd.DonHangs)
                .HasForeignKey(dh => dh.NguoiDungId)
                .OnDelete(DeleteBehavior.Restrict);
            // SanPham - Category
            modelBuilder.Entity<Product>()
       .HasOne(p => p.Category)
       .WithMany(c => c.Products)
       .HasForeignKey(p => p.CategoryId)
       .OnDelete(DeleteBehavior.Restrict);
            // NguoiDung - GioHang
            modelBuilder.Entity<GioHang>()
                .HasOne(g => g.NguoiDung)
                .WithMany(n => n.GioHangs)
                .HasForeignKey(g => g.NguoiDungId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product - GioHang
            modelBuilder.Entity<GioHang>()
                .HasOne(g => g.SanPham)
                .WithMany(p => p.GioHangs)
                .HasForeignKey(g => g.SanPhamId)
                .OnDelete(DeleteBehavior.Cascade);

            // DanhGiaSanPham - Product
            modelBuilder.Entity<DanhGiaSanPham>()
                .HasOne(dg => dg.Product)
                .WithMany(p => p.DanhGiaSanPhams)
                .HasForeignKey(dg => dg.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // DanhGiaSanPham - NguoiDung
            modelBuilder.Entity<DanhGiaSanPham>()
                .HasOne(dg => dg.NguoiDung)
                .WithMany(nd => nd.DanhGiaSanPhams)
                .HasForeignKey(dg => dg.NguoiDungId)
                .OnDelete(DeleteBehavior.Restrict);

        }

        private static string HashPassword(string password)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password)))
                               .Replace("-", "").ToLower();
        }
    }
}
