using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Models
{
    public class Distributor
    {
        [Key]
        public int DistributorId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string Email { get; set; }

        [Required, MaxLength(255)]
        public string Password { get; set; }

        [MaxLength(15)]
        public string Phone { get; set; }
    }
}
