using E_Commerce2._0.Common.Common.Enum;
namespace E_Commerce2._0.Models
    
{
    public class Seller
    {
        public int SellerId { get; set; }

        public string SellerName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Email {  get; set; } = string.Empty;

        public string ShopName {  get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime CreateAccount { get; set; } 

        public DateTime CreateProduct { get; set; }

        public string? OTP { get; set; }

        public DateTime? OTPExpiroy { get; set; }

        public Status SellerStatus { get; set; }

        public string? ProfilePath { get; set; }

    }
}
