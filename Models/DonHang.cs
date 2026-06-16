using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class DonHang
    {

        public int Id { get; set; }
        public string NguoiDungId { get; set; } = string.Empty;
        public DateTime NgayDat { get; set; } = DateTime.Now;
        public string TrangThai { get; set; } = "Chờ xử lý";
        public decimal TongTien { get; set; }     
        public string DiaChiGiaoHang { get; set; } = string.Empty;

        public string SoDienThoai { get; set; } = string.Empty;
        public string? GhiChu { get; set; }
        public string PhuongThucThanhToan { get; set; } = "Tiền mặt";

        // Navigation properties
        public NguoiDung? NguoiDung { get; set; }
        public ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();
    }
} 