using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Project.Pages.Admin.Accounts
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public new NguoiDung User { get; set; } = new NguoiDung();

        [BindProperty, DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [BindProperty, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [BindProperty, DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (id == null) return NotFound();
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null) return NotFound();
            
            // Assign user data directly
            User = user;
            
            // Clear ModelState to ensure form shows model values
            ModelState.Clear();
            
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id)) 
                    return NotFound();
                
                // Get the current user data from database
                var dbUser = await _context.NguoiDungs.FindAsync(id);
                if (dbUser == null) return NotFound();
                
                // Ensure User.Id is set correctly for form binding
                if (User != null)
                    User.Id = id;
                
                // Handle password change if requested
                bool passwordChangeRequested = !string.IsNullOrWhiteSpace(Password) || !string.IsNullOrWhiteSpace(CurrentPassword);
                
                if (passwordChangeRequested)
                {
                    // Validate current password
                    if (string.IsNullOrWhiteSpace(CurrentPassword))
                    {
                        ErrorMessage = "Vui lòng nhập mật khẩu hiện tại để xác nhận";
                        return Page();
                    }

                    string hashedCurrentPassword = Hash(CurrentPassword);
                    if (dbUser.MatKhau != hashedCurrentPassword)
                    {
                        ErrorMessage = "Mật khẩu hiện tại không đúng";
                        return Page();
                    }

                    // Validate new password
                    if (string.IsNullOrWhiteSpace(Password))
                    {
                        ErrorMessage = "Vui lòng nhập mật khẩu mới";
                        return Page();
                    }

                    if (Password != ConfirmPassword)
                    {
                        ErrorMessage = "Mật khẩu mới và xác nhận mật khẩu không khớp";
                        return Page();
                    }

                    if (Password.Length < 10)
                    {
                        ErrorMessage = "Mật khẩu mới phải có ít nhất 10 ký tự";
                        return Page();
                    }

                    // Update password
                    dbUser.MatKhau = Hash(Password);
                }

                // Validate required fields
                if (User == null || string.IsNullOrWhiteSpace(User.HoTen))
                {
                    ErrorMessage = "Vui lòng nhập họ và tên";
                    return Page();
                }
                
                if (string.IsNullOrWhiteSpace(User.Email))
                {
                    ErrorMessage = "Vui lòng nhập email";
                    return Page();
                }

                // Check email uniqueness only if email is being changed
                if (!string.IsNullOrWhiteSpace(User.Email) && User.Email.Trim() != dbUser.Email && 
                    await _context.NguoiDungs.AnyAsync(u => u.Email == User.Email.Trim() && u.Id != id))
                {
                    ErrorMessage = "Email này đã tồn tại cho tài khoản khác";
                    return Page();
                }
                
                // Update all fields from form
                dbUser.HoTen = User.HoTen?.Trim() ?? "";
                dbUser.Email = User.Email?.Trim() ?? dbUser.Email;
                dbUser.SoDienThoai = User.SoDienThoai?.Trim();
                dbUser.DiaChi = User.DiaChi?.Trim();
                dbUser.LaAdmin = User.LaAdmin;

                // Save changes
                await _context.SaveChangesAsync();
                
                TempData["Success"] = passwordChangeRequested ? 
                    "Cập nhật tài khoản và mật khẩu thành công!" : 
                    "Cập nhật tài khoản thành công!";
                    
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = "Có lỗi xảy ra: " + ex.Message;
                // Keep the current User data from form, just ensure ID is correct
                if (User != null)
                    User.Id = id;
                return Page();
            }
        }

        private static string Hash(string plain)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(plain)))
                               .Replace("-", "").ToLower();
        }
    }
} 