using E_Commerce2._0.Common.Common.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce2._0.Models
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        
        public int UserId { get; set; }

        public int Quantity { get; set; }

        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public Product Product { get; set; }


    }
}
