using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class GioHang
    {
        public int Id { get; set; }
        public string NguoiDungId { get; set; } = string.Empty;
        public int SanPhamId { get; set; }
        public int SoLuong { get; set; }
        public NguoiDung? NguoiDung { get; set; }
        public Product? SanPham { get; set; }
    }
} 