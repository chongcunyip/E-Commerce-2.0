using E_Commerce2._0.Common.Common.Enum;
using System.ComponentModel.DataAnnotations;

namespace E_Commerce2._0.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public int SellerId { get; set; }

        public Seller Seller { get; set; }

        public DateTime CreateProduct {  get; set; }

        public string? ProductImageUrl { get; set; }

        public ProductStatus ProductStatus { get; set; }

        public List<ProductImage> Images { get; set; } = new List<ProductImage>();
    }
}
