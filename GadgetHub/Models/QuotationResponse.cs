using System.ComponentModel.DataAnnotations;

namespace GadgetHub.Models
{
    public class QuotationResponse
    {
        [Key]
        public int Id { get; set; }
        public int QuotationRequestId { get; set; }
        public int DistributorId { get; set; }
        public decimal PricePerUnit { get; set; }
        public int AvailableQuantity { get; set; }
        public int EstimatedDeliveryDays { get; set; }
    }
}
