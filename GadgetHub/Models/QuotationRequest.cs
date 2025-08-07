using System;
using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Models
{
    public class QuotationRequest
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime RequestedDate { get; set; }
    }
}
