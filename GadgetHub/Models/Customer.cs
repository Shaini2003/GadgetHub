using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required, MaxLength(255)]
        public string Password { get; set; }

        [MaxLength(15)]
        public string Phone { get; set; }

        // Navigation properties
        public ICollection<Order> Orders { get; set; } = new List<Order>();

        // ADD THIS to fix the error:
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }

}
