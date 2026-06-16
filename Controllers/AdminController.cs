using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.Threading.Tasks;

namespace Project.Controllers
{
    [Authorize(Roles = "admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Trang dashboard admin
        public async Task<IActionResult> Index()
        {
            var users = await _context.NguoiDungs
                .OrderByDescending(u => u.LaAdmin) // Admin lên đầu
                .ThenBy(u => u.HoTen)
                .ToListAsync();
            return View(users);
        }

        // GET: Admin/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NguoiDung user, string password, bool LaAdmin)
        {
            if (await _context.NguoiDungs.AnyAsync(u => u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "Email này đã tồn tại");
                return View(user);
            }
            if (ModelState.IsValid)
            {
                user.Id = Guid.NewGuid().ToString();
                user.MatKhau = Hash(password);
                user.LaAdmin = LaAdmin;
                _context.NguoiDungs.Add(user);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm tài khoản thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: Admin/Edit/{id}
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null || user.LaAdmin) return NotFound();
            return View(user);
        }

        // POST: Admin/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, NguoiDung user, string password)
        {
            if (id != user.Id) return NotFound();
            if (await _context.NguoiDungs.AnyAsync(u => u.Email == user.Email && u.Id != id))
            {
                ModelState.AddModelError("Email", "Email này đã tồn tại");
                return View(user);
            }
            if (ModelState.IsValid)
            {
                var dbUser = await _context.NguoiDungs.FindAsync(id);
                if (dbUser == null || dbUser.LaAdmin) return NotFound();
                dbUser.HoTen = user.HoTen;
                dbUser.Email = user.Email;
                dbUser.SoDienThoai = user.SoDienThoai;
                dbUser.DiaChi = user.DiaChi;
                if (!string.IsNullOrWhiteSpace(password))
                    dbUser.MatKhau = Hash(password);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // GET: Admin/Delete/{id}
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null || user.LaAdmin) return NotFound();
            return View(user);
        }

        // POST: Admin/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null || user.LaAdmin) return NotFound();
            _context.NguoiDungs.Remove(user);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Danh sách đơn hàng cho admin
        public async Task<IActionResult> Orders(string? status = null)
        {
            var ordersQuery = _context.DonHangs
                .Include(o => o.ChiTietDonHangs)
                .ThenInclude(ct => ct.Product)
                .Include(o => o.ChiTietDonHangs)
                .AsQueryable();
            if (!string.IsNullOrEmpty(status))
            {
                ordersQuery = ordersQuery.Where(o => o.TrangThai == status);
            }
            var orders = await ordersQuery.OrderByDescending(o => o.NgayDat).ToListAsync();
            ViewBag.Status = status;
            return View(orders);
        }

        // Xem chi tiết đơn hàng cho admin
        public async Task<IActionResult> OrderDetail(int id)
        {
            var order = await _context.DonHangs
                .Include(o => o.NguoiDung)
                .Include(o => o.ChiTietDonHangs)
                .ThenInclude(ct => ct.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        // Duyệt đơn: Chờ xử lý -> Đến nhận hàng
        [HttpPost]
        public async Task<IActionResult> ApproveOrder(int id)
        {
            var order = await _context.DonHangs.FindAsync(id);
            if (order == null || order.TrangThai != "Chờ xử lý")
            {
                TempData["Error"] = "Không thể duyệt đơn này!";
                return RedirectToAction("Orders");
            }
            order.TrangThai = "Đến nhận hàng";
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã duyệt đơn hàng!";
            return RedirectToAction("Orders");
        }

        // Xác nhận thanh toán: Đến nhận hàng -> Đã hoàn thành
        [HttpPost]
        public async Task<IActionResult> CompleteOrder(int id)
        {
            var order = await _context.DonHangs.FindAsync(id);
            if (order == null || order.TrangThai != "Đến nhận hàng")
            {
                TempData["Error"] = "Không thể xác nhận đơn này!";
                return RedirectToAction("Orders");
            }
            order.TrangThai = "Đã hoàn thành";
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã xác nhận thanh toán thành công!";
            return RedirectToAction("Orders");
        }

        // Hàm hash mật khẩu SHA-256 (dùng lại từ AccountController)
        private static string Hash(string plain)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(plain)))
                               .Replace("-", "").ToLower();
        }
    }
} 