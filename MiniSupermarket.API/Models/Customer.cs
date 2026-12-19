using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Thực thể Khách hàng thân thiết: ánh xạ bảng Customers trong SQL Server
    // và giữ nguyên các ràng buộc Data Annotations của Buổi 2
    [Table("Customers")]
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // IDENTITY(1,1)
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
        public string CustomerName { get; set; } = string.Empty; // NVARCHAR(100)

        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
        [StringLength(15)]
        [Column(TypeName = "varchar(15)")] // VARCHAR(15)
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự!")]
        public string? Address { get; set; } // NVARCHAR(200), có thể để trống

        [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải là số nguyên không âm!")]
        public int RewardPoints { get; set; } = 0; // Mặc định 0

        [StringLength(50)]
        public string MembershipRank { get; set; } = "Chuẩn"; // NVARCHAR(50), mặc định 'Chuẩn'
    }
}
