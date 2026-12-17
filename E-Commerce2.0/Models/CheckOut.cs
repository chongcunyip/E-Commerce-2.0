using System.ComponentModel.DataAnnotations;
using E_Commerce2._0.Models;

namespace E_Commerce2._0.Models.ViewModels
{ 
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Full Name is required")]
        public string ReceiverName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string ShippingAddress { get; set; }

        public string? OrderNotes { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        // 初始化列表，防止空引用
        public List<Cart> CartItems { get; set; } = new List<Cart>();

        public decimal GrandTotal { get; set; }
    }
}