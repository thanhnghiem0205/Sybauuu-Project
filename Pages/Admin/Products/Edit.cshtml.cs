using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Project.Pages.Admin.Products
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        
        public EditModel(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public Product Product { get; set; } = new Product();
        
        [BindProperty]
        public IFormFile? ImageFile { get; set; }
        
        public List<Category> Categories { get; set; } = new List<Category>();
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
                var product = await _context.Products.FindAsync(id);
                if (product == null) 
                {
                    ErrorMessage = "Không tìm thấy sản phẩm";
                    return NotFound();
                }
                
                Product = product;
                
                // Clear ModelState để đảm bảo pre-fill data đúng
                ModelState.Clear();
                
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi tải sản phẩm: {ex.Message}";
                Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
                
                // Get id from route data
                if (!RouteData.Values.TryGetValue("id", out var idValue) || !int.TryParse(idValue?.ToString(), out int id))
                {
                    ErrorMessage = "Không tìm thấy ID sản phẩm";
                    return Page();
                }
                
                // Ensure Product.Id matches route parameter
                Product.Id = id;
                
                // Validate required fields manually
                if (string.IsNullOrWhiteSpace(Product.Name))
                {
                    ModelState.AddModelError("Product.Name", "Tên sản phẩm là bắt buộc");
                }
                
                if (Product.Price <= 0)
                {
                    ModelState.AddModelError("Product.Price", "Giá phải lớn hơn 0");
                }
                
                if (Product.CategoryId <= 0)
                {
                    ModelState.AddModelError("Product.CategoryId", "Vui lòng chọn danh mục");
                }

                // Handle image upload or URL
                await HandleImageAsync();

                if (!ModelState.IsValid)
                {
                    return Page();
                }
                
                var dbProduct = await _context.Products.FindAsync(Product.Id);
                if (dbProduct == null) 
                {
                    ErrorMessage = "Không tìm thấy sản phẩm để cập nhật";
                    return Page();
                }
                
                // Cập nhật thông tin
                dbProduct.Name = Product.Name?.Trim() ?? "";
                dbProduct.Description = Product.Description?.Trim() ?? "";
                dbProduct.Price = Product.Price;
                dbProduct.Stock = Product.Stock;
                dbProduct.CategoryId = Product.CategoryId;
                
                // Update image if changed
                if (!string.IsNullOrEmpty(Product.ImageUrl))
                {
                    dbProduct.ImageUrl = Product.ImageUrl;
                }
                
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật sản phẩm thành công!";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi cập nhật sản phẩm: {ex.Message}";
                Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
                return Page();
            }
        }

        private async Task HandleImageAsync()
        {
            // Check if user uploaded a new file
            if (ImageFile != null && ImageFile.Length > 0)
            {
                // Validate file
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("ImageFile", "Chỉ chấp nhận file ảnh JPG, PNG, GIF");
                    return;
                }
                
                if (ImageFile.Length > 5 * 1024 * 1024) // 5MB
                {
                    ModelState.AddModelError("ImageFile", "File ảnh không được vượt quá 5MB");
                    return;
                }
                
                // Create unique filename
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "Hinhanh");
                
                // Ensure directory exists
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                
                var filePath = Path.Combine(uploadsFolder, fileName);
                
                // Save file
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(fileStream);
                }
                
                // Set the ImageUrl to the uploaded file path
                Product.ImageUrl = $"/Hinhanh/{fileName}";
            }
            // If no file uploaded, keep existing URL (already set from form)
        }
    }
} 