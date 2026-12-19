namespace MiniSupermarket.WinForms
{
    // Các lớp DTO trung gian tại Client dùng chung cho các Form Buổi 4
    // (CategoryDto và CustomerDto đã được khai báo sẵn trong FormCategoryManagement.cs / FormCustomerManagement.cs)

    // Sản phẩm trả về từ GET /api/products
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    // Một dòng trong giỏ hàng POS
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int StockQuantity { get; set; } // Tồn kho tại thời điểm quét, dùng để chặn bán vượt tồn
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    // Tài khoản nhân viên trả về từ GET /api/users
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    // Kết quả thanh toán trả về từ POST /api/orders/checkout
    public class CheckoutResultDto
    {
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public int PointsEarned { get; set; }
        public string? CustomerName { get; set; }
    }

    // Báo cáo nhanh theo ngày trả về từ GET /api/orders/quick-report
    public class DailyReportDto
    {
        public DateTime Date { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string? BestSeller { get; set; }
        public int BestSellerQuantity { get; set; }
    }
}
