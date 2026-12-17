using System.ComponentModel.DataAnnotations;

namespace E_Commerce2._0.Models
{
    public class TransactionHistory
    {
        [Key]
        public int TransactionId { get; set; }

        public int OrderId { get; set; }    

        public DateTime TransactionDate { get; set; }

        public decimal PaymentMethod { get; set; }

        public int Quantity { get; set; }

        public int UserId { get; set; }


    }
}
