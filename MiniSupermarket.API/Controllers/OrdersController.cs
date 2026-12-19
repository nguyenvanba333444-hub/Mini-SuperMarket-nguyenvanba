using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/orders
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Warehouse bị chặn hoàn toàn khỏi bán hàng
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // POST /api/orders/checkout: thanh toán giỏ hàng tại quầy POS
        // Toàn bộ thao tác (tạo hóa đơn, trừ kho, cộng điểm) nằm trong 1 giao dịch: lỗi ở đâu thì hoàn tác hết.
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }
            if (request.Items.Any(i => i.Quantity <= 0))
            {
                return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0!" });
            }

            // Gộp các dòng trùng sản phẩm
            var lines = request.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();
            var ids = lines.Select(l => l.ProductId).ToList();

            using var tx = await _context.Database.BeginTransactionAsync();

            var products = await _context.Products.Where(p => ids.Contains(p.ProductId)).ToListAsync();
            if (products.Count != ids.Count)
            {
                return BadRequest(new { message = "Giỏ hàng có sản phẩm không còn tồn tại trong hệ thống!" });
            }

            foreach (var line in lines)
            {
                var p = products.First(x => x.ProductId == line.ProductId);
                if (p.StockQuantity < line.Quantity)
                {
                    return BadRequest(new { message = $"Sản phẩm '{p.ProductName}' chỉ còn {p.StockQuantity} trong kho!" });
                }
            }

            // Khách hàng thân thiết (tùy chọn) tra theo số điện thoại
            Customer? customer = null;
            string phone = (request.CustomerPhone ?? string.Empty).Trim();
            if (phone != string.Empty)
            {
                customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                if (customer == null)
                {
                    return BadRequest(new { message = "Không tìm thấy khách hàng thân thiết có số điện thoại này!" });
                }
            }

            // Đơn giá luôn lấy từ CSDL, không tin giá do Client gửi lên
            var order = new Order
            {
                OrderDate = DateTime.Now,
                CustomerId = customer?.CustomerId,
                StaffUsername = User.Identity?.Name ?? request.CashierUsername ?? string.Empty,
                PaymentMethod = "Tiền mặt",
                OrderDetails = new List<OrderDetail>()
            };

            decimal total = 0;
            foreach (var line in lines)
            {
                var p = products.First(x => x.ProductId == line.ProductId);
                order.OrderDetails.Add(new OrderDetail { ProductId = p.ProductId, Quantity = line.Quantity, UnitPrice = p.Price });
                total += p.Price * line.Quantity;
                p.StockQuantity -= line.Quantity; // Trừ tồn kho
            }
            order.TotalAmount = total;

            // Tích điểm: mỗi 10.000đ = 1 điểm; chỉ thăng hạng, không bao giờ hạ hạng
            int pointsEarned = 0;
            if (customer != null)
            {
                pointsEarned = (int)(total / 10000m);
                customer.RewardPoints += pointsEarned;
                customer.MembershipRank = UpgradeRank(customer.MembershipRank, customer.RewardPoints);
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(new
            {
                orderId = order.OrderId,
                totalAmount = order.TotalAmount,
                pointsEarned,
                customerName = customer?.CustomerName
            });
        }

        // GET /api/orders/quick-report?date=2026-12-19: báo cáo nhanh theo ngày (CHỈ Admin)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QuickReport([FromQuery] DateTime? date)
        {
            DateTime start = (date ?? DateTime.Today).Date;
            DateTime end = start.AddDays(1);

            var orders = _context.Orders.AsNoTracking().Where(o => o.OrderDate >= start && o.OrderDate < end);
            int totalOrders = await orders.CountAsync();
            decimal totalRevenue = await orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

            var best = await _context.OrderDetails.AsNoTracking()
                .Where(d => d.Order!.OrderDate >= start && d.Order.OrderDate < end)
                .GroupBy(d => new { d.ProductId, d.Product!.ProductName })
                .Select(g => new { g.Key.ProductName, Quantity = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Quantity)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                date = start,
                totalOrders,
                totalRevenue,
                bestSeller = best?.ProductName,
                bestSellerQuantity = best?.Quantity ?? 0
            });
        }

        // Ngưỡng hạng thẻ theo điểm tích lũy (Chuẩn < Bạc < Vàng < Bạch Kim)
        private static string UpgradeRank(string currentRank, int points)
        {
            string[] order = { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" };
            string byPoints = points >= 500 ? "Bạch Kim" : points >= 150 ? "Vàng" : points >= 50 ? "Bạc" : "Chuẩn";
            int cur = Array.IndexOf(order, currentRank);
            int nw = Array.IndexOf(order, byPoints);
            return nw > cur ? byPoints : currentRank;
        }
    }
}
