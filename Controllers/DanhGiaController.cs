using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.ViewModels;
using System.Security.Claims;

namespace Project.Controllers
{
    public class DanhGiaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DanhGiaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DanhGia/Index/5
        public async Task<IActionResult> Index(int productId)
        {
            var danhGias = await _context.DanhGiaSanPhams
                .Include(d => d.NguoiDung)
                .Where(d => d.ProductId == productId && d.IsActive)
                .OrderByDescending(d => d.NgayDanhGia)
                .ToListAsync();

            var viewModel = new DanhGiaListViewModel
            {
                ProductId = productId,
                DanhGias = danhGias.Select(d => new DanhGiaViewModel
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

            // Tính toán thống kê
            if (viewModel.DanhGias.Any())
            {
                viewModel.TrungBinhSao = Math.Round(viewModel.DanhGias.Average(d => d.SoSao), 1);
                viewModel.TongSoDanhGia = viewModel.DanhGias.Count;
                viewModel.SoDanhGia1Sao = viewModel.DanhGias.Count(d => d.SoSao == 1);
                viewModel.SoDanhGia2Sao = viewModel.DanhGias.Count(d => d.SoSao == 2);
                viewModel.SoDanhGia3Sao = viewModel.DanhGias.Count(d => d.SoSao == 3);
                viewModel.SoDanhGia4Sao = viewModel.DanhGias.Count(d => d.SoSao == 4);
                viewModel.SoDanhGia5Sao = viewModel.DanhGias.Count(d => d.SoSao == 5);
            }

            return View(viewModel);
        }

        // GET: DanhGia/Create/5
        public async Task<IActionResult> Create(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            // Kiểm tra xem người dùng đã đánh giá sản phẩm này chưa
            var existingReview = await _context.DanhGiaSanPhams
                .FirstOrDefaultAsync(d => d.ProductId == id && d.NguoiDungId == userId);

            if (existingReview != null)
            {
                TempData["ErrorMessage"] = "Bạn đã đánh giá sản phẩm này rồi!";
                return RedirectToAction("Detail", "Product", new { id = id });
            }

            var viewModel = new DanhGiaViewModel
            {
                ProductId = id,
                ProductName = product.Name
            };

            return View(viewModel);
        }

        // POST: DanhGia/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DanhGiaViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return RedirectToAction("Login", "Account");
                }

                // Kiểm tra xem người dùng đã đánh giá sản phẩm này chưa
                var existingReview = await _context.DanhGiaSanPhams
                    .FirstOrDefaultAsync(d => d.ProductId == viewModel.ProductId && d.NguoiDungId == userId);

                if (existingReview != null)
                {
                    TempData["ErrorMessage"] = "Bạn đã đánh giá sản phẩm này rồi!";
                    return RedirectToAction("Detail", "Product", new { id = viewModel.ProductId });
                }

                // Kiểm tra xem người dùng đã mua sản phẩm này chưa
                var hasPurchased = await _context.ChiTietDonHangs
                    .Include(c => c.DonHang)
                    .AnyAsync(c => c.ProductId == viewModel.ProductId && 
                                   c.DonHang.NguoiDungId == userId &&
                                   (c.DonHang.TrangThai == "Đã giao" || c.DonHang.TrangThai == "Đã hoàn thành"));

                var danhGia = new DanhGiaSanPham
                {
                    ProductId = viewModel.ProductId,
                    NguoiDungId = userId,
                    SoSao = viewModel.SoSao,
                    NoiDung = viewModel.NoiDung,
                    NgayDanhGia = DateTime.Now,
                    DaMua = hasPurchased,
                    IsActive = true
                };

                _context.Add(danhGia);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đánh giá của bạn đã được gửi thành công!";
                return RedirectToAction("Detail", "Product", new { id = viewModel.ProductId });
            }

            return View(viewModel);
        }

        // POST: DanhGia/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var danhGia = await _context.DanhGiaSanPhams.FindAsync(id);
            if (danhGia == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (danhGia.NguoiDungId != userId)
            {
                return Forbid();
            }

            _context.DanhGiaSanPhams.Remove(danhGia);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đánh giá đã được xóa!";
            return RedirectToAction("Detail", "Product", new { id = danhGia.ProductId });
        }
    }
} 