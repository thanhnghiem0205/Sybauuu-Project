using System.Text.Json.Serialization;
using System.Collections.Generic;

namespace Project.ViewModels   // nhớ đổi namespace theo cấu trúc project của bạn
{
	public class ProductDetailViewModel
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string? Description { get; set; }
		public string ImageUrl { get; set; } = string.Empty;
		public decimal Price { get; set; }
		public int Stock { get; set; }
		public string? CategoryName { get; set; }

		// danh sách phiên bản & màu đã giải mã từ JSON
		public List<string> Versions { get; set; } = new();
		public List<string> Colors { get; set; } = new();
        public Dictionary<string, decimal> PriceMap { get; set; } = new();

        // Thông tin đánh giá
        public double TrungBinhSao { get; set; }
        public int TongSoDanhGia { get; set; }
        public List<DanhGiaViewModel> DanhGiasGanDay { get; set; } = new();
    }
}
