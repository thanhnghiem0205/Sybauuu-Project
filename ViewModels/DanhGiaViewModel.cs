using System.ComponentModel.DataAnnotations;

namespace Project.ViewModels
{
    public class DanhGiaViewModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Vui lòng chọn số sao")]
        [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5 sao")]
        public int SoSao { get; set; }
        
        [Required(ErrorMessage = "Vui lòng nhập nội dung đánh giá")]
        [StringLength(500, ErrorMessage = "Nội dung đánh giá không được vượt quá 500 ký tự")]
        public string NoiDung { get; set; } = string.Empty;
        
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string NguoiDungId { get; set; } = string.Empty;
        public string NguoiDungHoTen { get; set; } = string.Empty;
        public DateTime NgayDanhGia { get; set; }
        public bool DaMua { get; set; }
    }

    public class DanhGiaListViewModel
    {
        public int ProductId { get; set; }
        public List<DanhGiaViewModel> DanhGias { get; set; } = new List<DanhGiaViewModel>();
        public double TrungBinhSao { get; set; }
        public int TongSoDanhGia { get; set; }
        public int SoDanhGia1Sao { get; set; }
        public int SoDanhGia2Sao { get; set; }
        public int SoDanhGia3Sao { get; set; }
        public int SoDanhGia4Sao { get; set; }
        public int SoDanhGia5Sao { get; set; }
    }
} 