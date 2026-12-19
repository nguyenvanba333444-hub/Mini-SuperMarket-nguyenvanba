using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    // Hóa đơn bán hàng tại quầy thu ngân
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now; // Thời điểm lập hóa đơn

        // Khách hàng thân thiết (có thể để trống với khách vãng lai)
        public int? CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

        [StringLength(50)]
        public string StaffUsername { get; set; } = string.Empty; // Nhân viên lập hóa đơn (admin / cashier)

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } // Tổng tiền

        [StringLength(50)]
        public string PaymentMethod { get; set; } = "Tiền mặt"; // Hình thức thanh toán

        // Quan hệ 1 - N: Một hóa đơn có nhiều dòng chi tiết
        [JsonIgnore]
        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
