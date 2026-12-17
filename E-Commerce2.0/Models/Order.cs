using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce2._0.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public int UserId { get; set; }

        // 🟢 新增：导航属性，方便以后通过 order.User 查用户信息
        [ForeignKey("UserId")]
        public User User { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")] // 建议指定精度
        public decimal TotalAmount { get; set; }

        public string OrderStatus { get; set; } // Pending, Completed, Cancelled

        public string ShippingAddress { get; set; } // 收货地址
        public string ReceiverName { get; set; }    // 收货人姓名
        public string PhoneNumber { get; set; }     // 联系电话
        public string PaymentMethod { get; set; }   // 支付方式 (COD, Bank Transfer)
        public string? OrderNotes { get; set; }     // 订单备注 (可选)

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    }
}
