using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class NguoiDung
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        [Required]
        public string HoTen { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string MatKhau { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        public bool LaAdmin { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public string? DeactivationReason { get; set; }
        public DateTime? DeactivationDate { get; set; }

        // Trường mới cho tính năng Quên mật khẩu
        public string? ResetCode { get; set; }
        public DateTime? ResetCodeExpiry { get; set; }

        public ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
        public ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();
        public ICollection<DanhGiaSanPham> DanhGiaSanPhams { get; set; } = new List<DanhGiaSanPham>();
    }
} 