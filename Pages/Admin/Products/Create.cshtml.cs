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
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<CreateModel> _logger;
        
        public CreateModel(ApplicationDbContext context, IWebHostEnvironment environment, ILogger<CreateModel> logger)
        {
            _context = context;
            _environment = environment;
            _logger = logger;
        }

        [BindProperty]
        public Product Product { get; set; } = new Product();
        
        [BindProperty]
        public IFormFile? ImageFile { get; set; }
        
        public List<Category> Categories { get; set; } = new List<Category>();
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            await LoadCategoriesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                await LoadCategoriesAsync();
                
                // Basic validation
                if (string.IsNullOrWhiteSpace(Product.Name))
                {
                    ErrorMessage = "Tên sản phẩm không được để trống";
                    return Page();
                }
                
                if (Product.Price <= 0)
                {
                    ErrorMessage = "Giá phải lớn hơn 0";
                    return Page();
                }
                
                if (Product.CategoryId <= 0)
                {
                    ErrorMessage = "Vui lòng chọn danh mục";
                    return Page();
                }

                // Handle image upload
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    // Validate file size (10MB max)
                    if (ImageFile.Length > 10 * 1024 * 1024)
                    {
                        ErrorMessage = "File ảnh quá lớn. Vui lòng chọn file nhỏ hơn 10MB";
                        return Page();
                    }
                    
                    // Validate file type
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ErrorMessage = "Chỉ chấp nhận file ảnh: JPG, PNG, GIF";
                        return Page();
                    }
                    
                    // Save file
                    var fileName = $"{Guid.NewGuid()}{fileExtension}";
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "Hinhanh");
                    
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);
                    
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(fileStream);
                    }
                    Product.ImageUrl = $"/Hinhanh/{fileName}";
                }
                else
                {
                    // Set default image if no image provided
                    Product.ImageUrl = "/Hinhanh/sp1.jpg";
                }

                // Set default values
                Product.CreatedDate = DateTime.Now;
                Product.IsActive = true;
                
                // Ensure required fields are not null
                if (string.IsNullOrWhiteSpace(Product.Description))
                    Product.Description = "Không có mô tả";
                
                // Set default JSON values
                Product.VersionsJson = "[]";
                Product.ColorsJson = "[]";
                Product.PriceMapJson = "{}";
                
                // Save to database
                _context.Products.Add(Product);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Thêm sản phẩm thành công!";
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                ErrorMessage = $"Lỗi khi thêm sản phẩm: {ex.Message}";
                return Page();
            }
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading categories");
                ErrorMessage = $"Lỗi khi tải danh mục: {ex.Message}";
                Categories = new List<Category>();
            }
        }
    }
} 