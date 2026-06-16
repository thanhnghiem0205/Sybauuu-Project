using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Project.Pages.Admin.Accounts
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public new NguoiDung User { get; set; } = new NguoiDung();

        [BindProperty, Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            User = new NguoiDung(); // Initialize the model
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Remove MatKhau from ModelState since we handle it separately
            ModelState.Remove("User.MatKhau");

            // Basic validation
            if (string.IsNullOrWhiteSpace(User.HoTen) || string.IsNullOrWhiteSpace(User.Email) || string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ thông tin bắt buộc");
                return Page();
            }

            if (await _context.NguoiDungs.AnyAsync(u => u.Email == User.Email))
            {
                ModelState.AddModelError("User.Email", "Email này đã tồn tại");
                return Page();
            }

            if (!ModelState.IsValid)
                return Page();

            User.Id = System.Guid.NewGuid().ToString();
            User.MatKhau = Hash(Password); // Set the hashed password
            _context.NguoiDungs.Add(User);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Tạo tài khoản thành công!";
            return RedirectToPage("Index");
        }

        private static string Hash(string plain)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(plain)))
                               .Replace("-", "").ToLower();
        }
    }
} 