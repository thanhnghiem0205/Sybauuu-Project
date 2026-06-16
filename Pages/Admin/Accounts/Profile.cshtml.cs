using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Project.Pages.Admin.Accounts
{
    public class ProfileModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public ProfileModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public NguoiDung UserInfo { get; set; } = new NguoiDung();

        [BindProperty, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return RedirectToPage("/Account/Login");
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Id == userId && u.LaAdmin);
            if (user == null) return RedirectToPage("/Account/Login");
            UserInfo = user;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return RedirectToPage("/Account/Login");
            var dbUser = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Id == userId && u.LaAdmin);
            if (dbUser == null) return RedirectToPage("/Account/Login");
            dbUser.HoTen = UserInfo.HoTen;
            dbUser.SoDienThoai = UserInfo.SoDienThoai;
            dbUser.DiaChi = UserInfo.DiaChi;
            if (!string.IsNullOrWhiteSpace(Password))
                dbUser.MatKhau = Hash(Password);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật thông tin thành công!";
            return RedirectToPage("Profile");
        }

        private static string Hash(string plain)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(plain)))
                               .Replace("-", "").ToLower();
        }
    }
} 