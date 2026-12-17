namespace E_Commerce2._0.Models.ViewModels
{
    public class UserDisplayProfile
    {
        public User User { get; set; }

        public List<Order> Orders { get; set; }

        public string CurrentPassword { get; set; }

        public string NewPassword { get; set; }

        public string ConfirmPassword { get; set; }

    }
}
