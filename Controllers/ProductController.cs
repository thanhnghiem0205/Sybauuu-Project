using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.ViewModels;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Project.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly JsonSerializerOptions _jsonOpt = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        /* ----------- Danh sách sản phẩm ----------- */

        public async Task<IActionResult> Index(string sort)
        {
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.DanhGiaSanPhams)
                .Where(p => p.IsActive);

            switch (sort)
            {
                case "price_asc":
                    products = products.OrderBy(p => p.Price);
                    break;

                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;

                case "rating_desc":
                    products = products.OrderByDescending(p =>
                        p.DanhGiaSanPhams.Any()
                            ? p.DanhGiaSanPhams.Average(d => d.SoSao)
                            : 0);
                    break;

                case "rating_asc":
                    products = products.OrderBy(p =>
                        p.DanhGiaSanPhams.Any()
                            ? p.DanhGiaSanPhams.Average(d => d.SoSao)
                            : 0);
                    break;
            }

            return View(await products.ToListAsync());
        }

        /* ----------- Chi tiết sản phẩm ----------- */
        public async Task<IActionResult> Detail(int id)
        {
            var product = await _context.Products
                                        .Include(p => p.Category)
                                        .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            if (product == null) return NotFound();

            // Lấy thông tin đánh giá
            var danhGias = await _context.DanhGiaSanPhams
                .Include(d => d.NguoiDung)
                .Where(d => d.ProductId == id && d.IsActive)
                .OrderByDescending(d => d.NgayDanhGia)
                .Take(3)
                .ToListAsync();

            var trungBinhSao = danhGias.Any() ? Math.Round(danhGias.Average(d => d.SoSao), 1) : 0;
            var tongSoDanhGia = danhGias.Count;

            // map sang ViewModel
            var vm = new ProductDetailViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                Stock = product.Stock,
                CategoryName = product.Category?.Name,

                Versions = string.IsNullOrWhiteSpace(product.VersionsJson)
                           ? new()
                           : JsonSerializer.Deserialize<List<string>>(product.VersionsJson, _jsonOpt) ?? new(),

                Colors = string.IsNullOrWhiteSpace(product.ColorsJson)
                           ? new()
                           : JsonSerializer.Deserialize<List<string>>(product.ColorsJson, _jsonOpt) ?? new(),

                // 👉 Gán PriceMap vào ViewModel
                PriceMap = string.IsNullOrWhiteSpace(product.PriceMapJson)
                           ? new()
                           : JsonSerializer.Deserialize<Dictionary<string, decimal>>(product.PriceMapJson, _jsonOpt) ?? new(),

                // Thông tin đánh giá
                TrungBinhSao = trungBinhSao,
                TongSoDanhGia = tongSoDanhGia,
                DanhGiasGanDay = danhGias.Select(d => new DanhGiaViewModel
                {
                    Id = d.Id,
                    SoSao = d.SoSao,
                    NoiDung = d.NoiDung,
                    ProductId = d.ProductId,
                    NguoiDungId = d.NguoiDungId,
                    NguoiDungHoTen = d.NguoiDung?.HoTen ?? "Ẩn danh",
                    NgayDanhGia = d.NgayDanhGia,
                    DaMua = d.DaMua
                }).ToList()
            };

            return View(vm);
        }

        /* ----------- Xem theo danh mục ----------- */
        public async Task<IActionResult> Category(int categoryId, string sort)
        {
            var products = _context.Products
        .Include(p => p.Category)
        .Include(p => p.DanhGiaSanPhams)
        .Where(p => p.IsActive && p.CategoryId == categoryId);

            switch (sort)
            {
                case "price_asc":
                    products = products.OrderBy(p => p.Price);
                    break;

                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;

                case "rating_desc":
                    products = products.OrderByDescending(p =>
                        p.DanhGiaSanPhams.Any()
                            ? p.DanhGiaSanPhams.Average(d => d.SoSao)
                            : 0);
                    break;

                case "rating_asc":
                    products = products.OrderBy(p =>
                        p.DanhGiaSanPhams.Any()
                            ? p.DanhGiaSanPhams.Average(d => d.SoSao)
                            : 0);
                    break;
            }
            ViewBag.CategoryId = categoryId;
            ViewBag.CategoryName = (await _context.Categories.FindAsync(categoryId))?.Name;

            return View(await products.ToListAsync());
                     
        }

        /* ----------- Tìm kiếm sản phẩm ----------- */
        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return View(new List<Project.Models.Product>());
            }
            var normalizedKeyword = RemoveVietnameseTone(keyword).ToLower();
            var products = await _context.Products
        .Include(p => p.Category)
        .Where(p => p.IsActive)
        .ToListAsync();

            products = products.Where(p =>
                    RemoveVietnameseTone(p.Name).ToLower().Contains(normalizedKeyword)
                    ||
                    RemoveVietnameseTone(p.Description ?? "").ToLower().Contains(normalizedKeyword)
                )
                .ToList();
            return View(products);
        }

        //Bỏ dấu tiếng việt
        private static string RemoveVietnameseTone(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            text = text.Normalize(NormalizationForm.FormD);

            StringBuilder sb = new StringBuilder();

            foreach (char c in text)
            {
                UnicodeCategory uc = CharUnicodeInfo.GetUnicodeCategory(c);

                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString()
                     .Normalize(NormalizationForm.FormC)
                     .Replace('đ', 'd')
                     .Replace('Đ', 'D');
        }

    }
}
