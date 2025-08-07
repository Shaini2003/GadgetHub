using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Models
{
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(100)]
        public string Email { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; }

        [Required, MaxLength(255)]
        public string Password { get; set; }

        [MaxLength(20)]
        public string Role { get; set; }  // e.g., "SuperAdmin", "Manager"
    }
}
