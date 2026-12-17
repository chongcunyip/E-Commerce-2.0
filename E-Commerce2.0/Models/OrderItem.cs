using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce2._0.Models
{
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        public int ProductId { get; set; }

        
        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        public string ProductImage { get; set; }

        public string ProductName { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; } // 下单时的单价 (Snapshot)

        [NotMapped] // 如果不想存数据库，可以加这个标签只在代码用
        public decimal TotalPrice => Quantity * UnitPrice;

        public List<OrderItem> OrderItems { get; set; }


    }
}
