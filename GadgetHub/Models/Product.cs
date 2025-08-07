using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public decimal Price { get; set; }  // Just for reference
        public string Category { get; set; }
        public string ImageUrl { get; set; }
    }
}
