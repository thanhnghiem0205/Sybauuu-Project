using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class ChiTietDonHang
    {
        public int Id { get; set; }
        public int DonHangId { get; set; }
        public int ProductId { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaBan { get; set; }

        // Navigation
        public DonHang? DonHang { get; set; }
        public Product? Product { get; set; }
    }
} 