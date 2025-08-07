namespace AdminClient.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("QuotationResponses")]
    public partial class QuotationRespons
    {
        public int Id { get; set; }

        public int QuotationRequestId { get; set; }

        public int DistributorId { get; set; }

        public decimal PricePerUnit { get; set; }

        public int AvailableQuantity { get; set; }

        public int EstimatedDeliveryDays { get; set; }
    }
}
