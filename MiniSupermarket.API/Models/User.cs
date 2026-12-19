using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Tài khoản nhân viên (Buổi 4): lưu trong SQL Server thay cho tài khoản cứng admin/cashier
    // Vai trò hợp lệ: Admin / Cashier / Warehouse
    [Table("Users")]
    public class User
    {
        public static readonly string[] ValidRoles = { "Admin", "Cashier", "Warehouse" };

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        // Mật khẩu KHÔNG lưu dạng thô: chỉ lưu chuỗi băm PBKDF2
        [Required]
        [StringLength(200)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên không được để trống!")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Cashier";

        public bool IsActive { get; set; } = true; // false = tài khoản đã bị khóa
    }
}
