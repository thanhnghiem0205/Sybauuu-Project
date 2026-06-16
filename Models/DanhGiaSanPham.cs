using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class DanhGiaSanPham
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        
        [Required]
        public string NguoiDungId { get; set; } = string.Empty;
        public NguoiDung? NguoiDung { get; set; }
        
        [Required]
        [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5 sao")]
        public int SoSao { get; set; }
        
        [Required]
        [StringLength(500, ErrorMessage = "Nội dung đánh giá không được vượt quá 500 ký tự")]
        public string NoiDung { get; set; } = string.Empty;
        
        public DateTime NgayDanhGia { get; set; } = DateTime.Now;
        
        public bool DaMua { get; set; } = false; // Xác nhận người dùng đã mua sản phẩm
        
        public bool IsActive { get; set; } = true; // Ẩn/hiện đánh giá
    }
} 