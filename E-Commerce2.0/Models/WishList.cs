using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce2._0.Models
{
    public class WishList
    {
        [Key]
        public int WishId { get; set; }

        public int UserId { get; set; }

        public int ProductId { get; set; }

        [ForeignKey("ProductId")]

        public virtual Product Product { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
