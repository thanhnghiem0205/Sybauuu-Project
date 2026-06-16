using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Project.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly Project.Services.IEmailService _emailService;

        public AccountController(ApplicationDbContext context, Project.Services.IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        /* ----------  GET  /Account/Register  ---------- */
        [HttpGet]
        public IActionResult Register() => View();   // tự tìm /Views/Account/Register.cshtml

        /* ----------  POST: /Account/Register  ---------- */
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string fullname, string email,
                                                  string phone, string password, string confirm)
        {
            try
            {
                // 1. Validation cơ bản
                if (string.IsNullOrWhiteSpace(fullname) || string.IsNullOrWhiteSpace(email) || 
                    string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirm))
                {
                    ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                    return View();
                }

                // 2. Kiểm tra mật khẩu khớp
                if (password != confirm)
                {
                    ViewBag.Error = "Mật khẩu xác nhận không khớp";
                    return View();
                }

                // 3. Kiểm tra email đã tồn tại
                if (await _context.NguoiDungs.AnyAsync(u => u.Email == email))
                {
                    ViewBag.Error = "Email này đã được sử dụng";
                    return View();
                }

                // 4. Kiểm tra số điện thoại đã tồn tại
                if (!string.IsNullOrWhiteSpace(phone) && await _context.NguoiDungs.AnyAsync(u => u.SoDienThoai == phone))
                {
                    ViewBag.Error = "Số điện thoại này đã được sử dụng";
                    return View();
                }

                // 5. Tạo user mới
                var user = new NguoiDung
                {
                    HoTen = fullname.Trim(),
                    Email = email.Trim().ToLower(),
                    SoDienThoai = phone?.Trim(),
                    MatKhau = Hash(password),
                    LaAdmin = false
                };

                _context.NguoiDungs.Add(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Đăng ký thành công! Bạn có thể đăng nhập ngay bây giờ.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Có lỗi xảy ra: " + ex.Message;
                return View();
            }
        }


        /* ----------  GET  /Account/Login  ---------- */
        [HttpGet]
        public IActionResult Login() => View();      // /Views/Account/Login.cshtml

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            // 1. Validation cơ bản
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ email và mật khẩu";
                return View();
            }

            // 2. Tìm user theo email
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == email);

            // 3. Kiểm tra email & mật khẩu (hash password trước khi so sánh)
            string hashedPassword = Hash(password);
            if (user == null || user.MatKhau != hashedPassword)
            {
                ViewBag.Error = "Email hoặc mật khẩu không đúng";
                return View();
            }

            // 4. Kiểm tra tài khoản có bị vô hiệu hóa không (chỉ áp dụng cho user thường)
            if (!user.LaAdmin && !user.IsActive)
            {
                ViewBag.Error = "Tài khoản đã bị vô hiệu hóa.";
                if (!string.IsNullOrEmpty(user.DeactivationReason))
                {
                    ViewBag.Error += $" Lý do: {user.DeactivationReason}";
                }
                return View();
            }

            // 5. Tạo cookie đăng nhập
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.HoTen),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.LaAdmin ? "admin" : "customer")
            };
            
            var identity = new ClaimsIdentity(claims, "CookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("CookieAuth", principal, new AuthenticationProperties
            {
                IsPersistent = true, // Remember me
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
            });

            // 6. Redirect dựa trên role
            if (user.LaAdmin)
            {
                TempData["Success"] = $"Chào mừng Admin {user.HoTen}!";
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                TempData["Success"] = $"Chào mừng {user.HoTen}!";
                return RedirectToAction("TrangHome", "Home");
            }
        }


        /* ----------  FORGOT PASSWORD FLOW  ---------- */

        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Vui lòng nhập Email";
                return View();
            }

            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == email.ToLower().Trim());
            if (user == null)
            {
                ViewBag.Error = "Email không tồn tại trong hệ thống";
                return View();
            }

            // Tạo mã ngẫu nhiên 6 số
            string resetCode = new Random().Next(100000, 999999).ToString();
            user.ResetCode = resetCode;
            user.ResetCodeExpiry = DateTime.Now.AddMinutes(15); // Hết hạn sau 15p

            await _context.SaveChangesAsync();

            // GỬI EMAIL THỰC TẾ
            string subject = "Mã xác nhận khôi phục mật khẩu - Sybauuu Shop";
            string message = $@"
                <div style='font-family: sans-serif; padding: 20px; border: 1px solid #eee; border-radius: 10px; max-width: 500px;'>
                    <h2 style='color: #d70018;'>Xác nhận thay đổi mật khẩu</h2>
                    <p>Chào bạn,</p>
                    <p>Chúng tôi đã nhận được yêu cầu khôi phục mật khẩu của bạn. Vui lòng sử dụng mã xác thực dưới đây để hoàn tất quy trình:</p>
                    <div style='background: #f4f4f4; padding: 20px; text-align: center; font-size: 32px; font-weight: bold; letter-spacing: 10px; color: #111; margin: 20px 0;'>
                        {resetCode}
                    </div>
                    <p style='color: #666; font-size: 13px;'>Lưu ý: Mã này sẽ hết hạn sau 15 phút. Nếu bạn không yêu cầu thay đổi mật khẩu, vui lòng bỏ qua email này.</p>
                    <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;' />
                    <p style='font-size: 12px; color: #999;'>Đây là email tự động, vui lòng không phản hồi.</p>
                </div>";

            try {
                await _emailService.SendEmailAsync(user.Email, subject, message);
                TempData["Success"] = "Mã xác thực đã được gửi tới Email của bạn!";
            } catch (Exception ex) {
                // Hiển thị lỗi chi tiết để gỡ lỗi (nên ẩn đi khi đưa lên production)
                TempData["Success"] = $"Lỗi gửi mail: {ex.Message}. DEMO: Mã của bạn là {resetCode}";
            }
            
            return RedirectToAction("ResetPassword", new { email = user.Email });
        }

        [HttpGet]
        public IActionResult ResetPassword(string email)
        {
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string email, string code, string password, string confirm)
        {
            ViewBag.Email = email;

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirm))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }

            if (password != confirm)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp";
                return View();
            }

            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == email && u.ResetCode == code);

            if (user == null)
            {
                ViewBag.Error = "Mã xác thực không đúng";
                return View();
            }

            if (user.ResetCodeExpiry < DateTime.Now)
            {
                ViewBag.Error = "Mã xác thực đã hết hạn";
                return View();
            }

            // Cập nhật mật khẩu mới
            user.MatKhau = Hash(password);
            user.ResetCode = null; // Xóa mã sau khi dùng
            user.ResetCodeExpiry = null;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công! Hãy đăng nhập bằng mật khẩu mới.";
            return RedirectToAction("Login");
        }

        /* ----------  GET  /Account/Logout  ---------- */
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("TrangHome", "Home");
        }

        /* ----------  GET  /Account/Profile  ---------- */
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userId == null) return RedirectToAction("Login");
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Id == userId && !u.LaAdmin);
            if (user == null || !user.IsActive) return RedirectToAction("Login");
            
            // Tính toán tổng chi tiêu tích lũy
            ViewBag.TongChiTieu = await _context.DonHangs
                .Where(o => o.NguoiDungId == userId && o.TrangThai == "Đã hoàn thành")
                .SumAsync(o => (decimal?)o.TongTien) ?? 0;

            return View(user);
        }

        /* ----------  POST: /Account/Profile  ---------- */
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(string HoTen, string Email, string SoDienThoai, string DiaChi, 
                                   string CurrentPassword, string Password, string ConfirmPassword)
        {
            try
            {
                var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userId == null) return RedirectToAction("Login");
                
                var dbUser = _context.NguoiDungs.FirstOrDefault(u => u.Id == userId && !u.LaAdmin);
                if (dbUser == null || !dbUser.IsActive) return RedirectToAction("Login");

                // Preserve form data for view
                ViewBag.HoTen = HoTen;
                ViewBag.SoDienThoai = SoDienThoai;
                ViewBag.DiaChi = DiaChi;

                // Handle password change if requested
                bool passwordChangeRequested = !string.IsNullOrWhiteSpace(Password) || !string.IsNullOrWhiteSpace(CurrentPassword);
                
                if (passwordChangeRequested)
                {
                    // Validate current password
                    if (string.IsNullOrWhiteSpace(CurrentPassword))
                    {
                        ViewBag.ErrorMessage = "Vui lòng nhập mật khẩu hiện tại để xác nhận";
                        return View(dbUser);
                    }

                    string hashedCurrentPassword = Hash(CurrentPassword);
                    if (dbUser.MatKhau != hashedCurrentPassword)
                    {
                        ViewBag.ErrorMessage = "Mật khẩu hiện tại không đúng";
                        return View(dbUser);
                    }

                    // Validate new password
                    if (string.IsNullOrWhiteSpace(Password))
                    {
                        ViewBag.ErrorMessage = "Vui lòng nhập mật khẩu mới";
                        return View(dbUser);
                    }

                    if (Password != ConfirmPassword)
                    {
                        ViewBag.ErrorMessage = "Mật khẩu mới và xác nhận mật khẩu không khớp";
                        return View(dbUser);
                    }

                    if (Password.Length < 10)
                    {
                        ViewBag.ErrorMessage = "Mật khẩu mới phải có ít nhất 10 ký tự";
                        return View(dbUser);
                    }

                    // Update password
                    dbUser.MatKhau = Hash(Password);
                }

                // Validate required fields
                if (string.IsNullOrWhiteSpace(HoTen))
                {
                    ViewBag.ErrorMessage = "Vui lòng nhập họ và tên";
                    return View(dbUser);
                }

                // Update basic information from form
                dbUser.HoTen = HoTen.Trim();
                dbUser.SoDienThoai = SoDienThoai?.Trim();
                dbUser.DiaChi = DiaChi?.Trim();
                // Email is readonly, so don't update it

                // Save changes
                _context.SaveChanges();
                
                TempData["Success"] = passwordChangeRequested ? 
                    "Cập nhật thông tin và mật khẩu thành công!" : 
                    "Cập nhật thông tin thành công!";
                    
                return RedirectToAction("Profile");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Có lỗi xảy ra: " + ex.Message;
                ViewBag.HoTen = HoTen;
                ViewBag.SoDienThoai = SoDienThoai;
                ViewBag.DiaChi = DiaChi;
                var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
                var user = _context.NguoiDungs.FirstOrDefault(u => u.Id == userId && !u.LaAdmin);
                return View(user ?? new NguoiDung());
            }
        }

        /* ----------  Hàm băm SHA‑256  ---------- */
        private static string Hash(string plain)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(plain)))
                               .Replace("-", "").ToLower();
        }
    }
}
