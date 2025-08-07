namespace DistributorClient.Models
{
    public class QuotationRequest
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime RequestedDate { get; set; }
    }
}
