namespace DistributorClient.Models
{
    public class QuotationResponse
    {
        public int Id { get; set; }
        public int QuotationRequestId { get; set; }
        public int DistributorId { get; set; }
        public decimal PricePerUnit { get; set; }
        public int AvailableQuantity { get; set; }
        public int EstimatedDeliveryDays { get; set; }
    }
}
