using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.Security.Claims;
using System.Text.Json;
using static Project.Controllers.CartController;

namespace Project.Controllers
{
	[Authorize] // Bắt buộc đăng nhập
	public class OrderController : Controller
	{
		private readonly ApplicationDbContext _context;

		public OrderController(ApplicationDbContext context)
		{
			_context = context;
		}

		[HttpPost]
		[Authorize]
		[HttpPost]
public async Task<IActionResult> BuyNow(int productId)
{
    // Kiểm tra sản phẩm
    var product = await _context.Products
        .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive);

    if (product == null)
    {
        TempData["Error"] = "Sản phẩm không tồn tại!";
        return RedirectToAction("TrangHome", "Home");
    }

    if (product.Stock < 1)
    {
        TempData["Error"] = "Sản phẩm đã hết hàng!";
        return RedirectToAction("Detail", "Product", new { id = productId });
    }

    // Lấy giỏ hàng
    var cart = GetCart();

    // Kiểm tra đã có trong giỏ chưa
    var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

    if (existingItem != null)
    {
        existingItem.Quantity += 1;
    }
    else
    {
        cart.Items.Add(new CartItem
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Price = product.Price,
            ImageUrl = product.ImageUrl,
            Quantity = 1
        });
    }

    // Lưu giỏ hàng
    SaveCart(cart);

    // Chuyển thẳng tới trang thanh toán
    return RedirectToAction("Checkout", "Order");
}

        // Lưu giỏ hàng vào Session
        private void SaveCart(CartViewModel cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("Cart", cartJson);
        }

        // Hiển thị trang checkout
        public async Task<IActionResult> Checkout()
		{
			var cart = GetCart();
			if (!cart.Items.Any())
			{
				TempData["Error"] = "Giỏ hàng trống!";
				return RedirectToAction("Index", "Cart");
			}

            // Lấy thông tin hạng thành viên (Tính toán trực tiếp từ lịch sử đơn hàng)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var tongChiTieu = await _context.DonHangs
                .Where(o => o.NguoiDungId == userId && o.TrangThai == "Đã hoàn thành")
                .SumAsync(o => (decimal?)o.TongTien) ?? 0;
            
            var rank = LoyaltyHelper.GetRank(tongChiTieu);
            var discountRate = LoyaltyHelper.GetDiscountRate(tongChiTieu);
            var discountAmount = cart.TotalPrice * discountRate;

            ViewBag.UserRank = rank;
            ViewBag.DiscountAmount = discountAmount;
            ViewBag.FinalTotal = cart.TotalPrice - discountAmount;
            ViewBag.HasFreeExpress = LoyaltyHelper.HasFreeExpressShipping(rank);

			var checkoutViewModel = new CheckoutViewModel
			{
				Cart = cart,
				ShippingInfo = new ShippingInfo()
			};

			return View(checkoutViewModel);
		}

		// Xử lý đặt hàng
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> PlaceOrder(ShippingInfo shippingInfo)
		{
			try
			{
				var cart = GetCart();
				if (!cart.Items.Any())
				{
					TempData["Error"] = "Giỏ hàng trống!";
					return RedirectToAction("Index", "Cart");
				}

				// Lấy thông tin user
				var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
				if (string.IsNullOrEmpty(userId))
				{
					TempData["Error"] = "Vui lòng đăng nhập!";
					return RedirectToAction("Login", "Account");
				}

				var user = await _context.NguoiDungs.FindAsync(userId);
				if (user == null)
				{
					TempData["Error"] = "Không tìm thấy thông tin người dùng!";
					return RedirectToAction("Login", "Account");
				}

				// Tính toán giảm giá lại để bảo mật (Tính toán từ lịch sử đơn hàng)
                var tongChiTieu = await _context.DonHangs
                    .Where(o => o.NguoiDungId == userId && o.TrangThai == "Đã hoàn thành")
                    .SumAsync(o => (decimal?)o.TongTien) ?? 0;

                var rank = LoyaltyHelper.GetRank(tongChiTieu);
                var discountRate = LoyaltyHelper.GetDiscountRate(tongChiTieu);
                var finalPrice = cart.TotalPrice * (1 - discountRate);

				// Tạo đơn hàng
				var order = new DonHang
				{
					NguoiDungId = userId,
					NgayDat = DateTime.Now,
					TrangThai = shippingInfo.PaymentMethod == "Ngân hàng" ? "Chờ thanh toán" : "Chờ xử lý",
					TongTien = finalPrice,
					DiaChiGiaoHang = shippingInfo.Address,
					SoDienThoai = shippingInfo.Phone,
					GhiChu = shippingInfo.Note,
					PhuongThucThanhToan = shippingInfo.PaymentMethod
				};

				_context.DonHangs.Add(order);
				await _context.SaveChangesAsync();

				// Tạo chi tiết đơn hàng
				foreach (var item in cart.Items)
				{
					var orderDetail = new ChiTietDonHang
					{
						DonHangId = order.Id,
						ProductId = item.ProductId,
						SoLuong = item.Quantity,
						GiaBan = item.Price
					};

					_context.ChiTietDonHangs.Add(orderDetail);

					// Cập nhật số lượng tồn kho
					var product = await _context.Products.FindAsync(item.ProductId);
					if (product != null)
					{
						product.Stock -= item.Quantity;
					}
				}

				await _context.SaveChangesAsync();

				// Xóa giỏ hàng
				HttpContext.Session.Remove("Cart");

				// Nếu thanh toán chuyển khoản, hiển thị thông báo đặc biệt
				if (shippingInfo.PaymentMethod == "Ngân hàng")
				{
					TempData["Success"] = $"Đặt hàng thành công! Mã đơn hàng: {order.Id}. Vui lòng thanh toán để đơn hàng được xử lý.";
				}
				else
				{
					TempData["Success"] = $"Đặt hàng thành công! Mã đơn hàng: {order.Id}";
				}
				
				return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
			}
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi khi đặt hàng: {ex.Message} | Chi tiết: {ex.InnerException?.Message}";
                return RedirectToAction("Checkout");
            }
        }

        // Trang xác nhận đơn hàng
        public async Task<IActionResult> OrderConfirmation(int orderId)
		{
			var order = await _context.DonHangs
				.Include(o => o.ChiTietDonHangs)
				.ThenInclude(ct => ct.Product)
				.FirstOrDefaultAsync(o => o.Id == orderId);

			if (order == null)
			{
				return NotFound();
			}

			return View(order);
		}

		// Danh sách đơn hàng của user
		public async Task<IActionResult> MyOrders()
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			if (string.IsNullOrEmpty(userId))
			{
				return RedirectToAction("Login", "Account");
			}

			var orders = await _context.DonHangs
				.Where(o => o.NguoiDungId == userId)
				.OrderByDescending(o => o.NgayDat)
				.ToListAsync();

			return View(orders);
		}

		// Chi tiết đơn hàng
		public async Task<IActionResult> OrderDetail(int id)
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			if (string.IsNullOrEmpty(userId))
			{
				return RedirectToAction("Login", "Account");
			}

			var order = await _context.DonHangs
				.Include(o => o.NguoiDung)
				.Include(o => o.ChiTietDonHangs)
				.ThenInclude(ct => ct.Product)
				.FirstOrDefaultAsync(o => o.Id == id && o.NguoiDungId == userId);

			if (order == null)
			{
				return NotFound();
			}

			return View(order);
		}

		// Hủy đơn hàng
		[HttpPost]
		public async Task<IActionResult> CancelOrder(int orderId)
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			if (string.IsNullOrEmpty(userId))
			{
				return RedirectToAction("Login", "Account");
			}

			var order = await _context.DonHangs
				.FirstOrDefaultAsync(o => o.Id == orderId && o.NguoiDungId == userId);

			if (order == null)
			{
				return NotFound();
			}

			if (order.TrangThai != "Chờ xử lý" && order.TrangThai != "Chờ thanh toán")
			{
				TempData["Error"] = "Không thể hủy đơn hàng này!";
				return RedirectToAction("OrderDetail", new { id = orderId });
			}

			order.TrangThai = "Đã hủy";
			await _context.SaveChangesAsync();

			TempData["Success"] = "Đã hủy đơn hàng thành công!";
			return RedirectToAction("MyOrders");
		}

		// Lấy thông tin giỏ hàng từ Session
		private CartViewModel GetCart()
		{
			var cartJson = HttpContext.Session.GetString("Cart");
			if (string.IsNullOrEmpty(cartJson))
			{
				return new CartViewModel();
			}

			return JsonSerializer.Deserialize<CartViewModel>(cartJson) ?? new CartViewModel();
		}
	}

	// ViewModel cho checkout
	public class CheckoutViewModel
	{
		public CartViewModel Cart { get; set; } = new CartViewModel();
		public ShippingInfo ShippingInfo { get; set; } = new ShippingInfo();
	}

	public class ShippingInfo
	{
		public string FullName { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
		public string Address { get; set; } = string.Empty;
		public string Note { get; set; } = string.Empty;
		public string PaymentMethod { get; set; } = "Tiền mặt";
	}


}
