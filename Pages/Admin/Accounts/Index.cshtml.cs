using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Project.Pages.Admin.Accounts
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<IndexModel> _logger;
        
        public IndexModel(ApplicationDbContext context, ILogger<IndexModel> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IList<NguoiDung> Users { get; set; } = new List<NguoiDung>();

        public async Task OnGetAsync()
        {
            try
            {
                _logger.LogInformation("Starting to load users...");
                
                Users = await _context.NguoiDungs
                    .OrderByDescending(u => u.LaAdmin)
                    .ThenBy(u => u.HoTen)
                    .ToListAsync();
                    
                _logger.LogInformation($"Successfully loaded {Users.Count} users");
                
                if (Users.Count == 0)
                {
                    _logger.LogWarning("No users found in database");
                    
                    // Check if database is accessible
                    var dbExists = await _context.Database.CanConnectAsync();
                    _logger.LogInformation($"Database connection test: {(dbExists ? "SUCCESS" : "FAILED")}");
                    
                    if (!dbExists)
                    {
                        TempData["Error"] = "Không thể kết nối đến database!";
                    }
                    else
                    {
                        // Check total count manually
                        var totalCount = await _context.NguoiDungs.CountAsync();
                        _logger.LogInformation($"Total users in database: {totalCount}");
                        
                        if (totalCount == 0)
                        {
                            TempData["Error"] = "Database không có dữ liệu người dùng nào!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading users from database");
                Users = new List<NguoiDung>();
                TempData["Error"] = $"Lỗi tải dữ liệu: {ex.Message}";
            }
        }

        public async Task<IActionResult> OnPostDeactivateAsync(string userId, string adminPassword, string reason)
        {
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Không tìm thấy ID người dùng!";
                return RedirectToPage();
            }

            // Xác thực mật khẩu admin
            if (adminPassword != "1314")
            {
                TempData["Error"] = "Mật khẩu admin không đúng!";
                return RedirectToPage();
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                TempData["Error"] = "Vui lòng nhập lý do vô hiệu hóa!";
                return RedirectToPage();
            }

            var user = await _context.NguoiDungs.FindAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy người dùng!";
                return RedirectToPage();
            }

            if (user.LaAdmin)
            {
                TempData["Error"] = "Không thể vô hiệu hóa tài khoản Admin!";
                return RedirectToPage();
            }

            // Vô hiệu hóa tài khoản
            user.IsActive = false;
            user.DeactivationReason = reason;
            user.DeactivationDate = DateTime.Now;

            await _context.SaveChangesAsync();
            _logger.LogInformation($"Deactivated user: {user.HoTen} (ID: {userId})");

            TempData["Success"] = $"Đã vô hiệu hóa tài khoản {user.HoTen} thành công!";
            
            // Reload data để hiển thị trạng thái mới
            await OnGetAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostActivateAsync(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Không tìm thấy ID người dùng!";
                return RedirectToPage();
            }

            var user = await _context.NguoiDungs.FindAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy người dùng!";
                return RedirectToPage();
            }

            if (user.LaAdmin)
            {
                TempData["Error"] = "Không thể kích hoạt tài khoản Admin!";
                return RedirectToPage();
            }

            // Kích hoạt lại tài khoản
            user.IsActive = true;
            user.DeactivationReason = null;
            user.DeactivationDate = null;

            await _context.SaveChangesAsync();
            _logger.LogInformation($"Activated user: {user.HoTen} (ID: {userId})");

            TempData["Success"] = $"Đã kích hoạt lại tài khoản {user.HoTen} thành công!";
            
            // Reload data để hiển thị trạng thái mới
            await OnGetAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string userId, string adminPassword)
        {
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "Không tìm thấy ID người dùng!";
                return RedirectToPage();
            }

            // Xác thực mật khẩu admin
            if (adminPassword != "1314")
            {
                TempData["Error"] = "Mật khẩu admin không đúng!";
                return RedirectToPage();
            }

            var user = await _context.NguoiDungs.FindAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "Không tìm thấy người dùng!";
                return RedirectToPage();
            }

            if (user.LaAdmin)
            {
                TempData["Error"] = "Không thể xóa tài khoản Admin!";
                return RedirectToPage();
            }

            var userName = user.HoTen;
            _context.NguoiDungs.Remove(user);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Deleted user: {userName} (ID: {userId})");

            TempData["Success"] = $"Đã xóa tài khoản {userName} thành công!";
            
            // Reload data để hiển thị danh sách mới
            await OnGetAsync();
            return Page();
        }
    }
} 