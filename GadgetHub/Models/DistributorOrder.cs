using System;
using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Models
{
    public class DistributorOrder
    {
        [Key]
        public int Id { get; set; }
        public int DistributorId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
    }
}
