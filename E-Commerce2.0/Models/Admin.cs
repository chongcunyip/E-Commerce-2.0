using System.ComponentModel.DataAnnotations;

namespace E_Commerce2._0.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        public string AdminName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;


    }
}
