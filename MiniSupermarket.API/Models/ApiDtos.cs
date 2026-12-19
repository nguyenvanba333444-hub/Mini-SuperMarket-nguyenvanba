using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    // ===== Sản phẩm =====
    public class ProductRequestDto
    {
        [Required(ErrorMessage = "Mã vạch sản phẩm không được trống")]
        [StringLength(50)]
        public string Barcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [Range(0, 1000000000, ErrorMessage = "Đơn giá không hợp lệ!")]
        public decimal Price { get; set; }

        [Range(0, 1000000, ErrorMessage = "Số lượng tồn kho không hợp lệ!")]
        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }

        public int? SupplierId { get; set; }
    }

    public class ProductResponseDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    // ===== Tài khoản =====
    public class CreateUserRequestDto
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập phải từ 3 đến 50 ký tự!")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 ký tự trở lên!")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordRequestDto
    {
        // Để trống => đặt lại về mật khẩu mặc định 123456
        public string? NewPassword { get; set; }
    }

    // ===== Thanh toán POS =====
    public class CheckoutRequestDto
    {
        public string? CashierUsername { get; set; } // Chỉ để tham khảo, server lấy tên từ JWT Token
        public string? CustomerPhone { get; set; }
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // Server bỏ qua, luôn lấy giá trong CSDL
    }
}
