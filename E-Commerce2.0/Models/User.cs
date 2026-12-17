using E_Commerce2._0.Common.Common.Enum;

namespace E_Commerce2._0.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime CreateAccount { get; set; } = DateTime.Now;

        public string? OTP { get; set; } = string.Empty;

        public Status UserStatus { get; set; } 

        public DateTime? OTPExpiroy { get; set; }

        public List<Cart> Carts { get; set; }
    }
}
