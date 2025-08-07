namespace AdminClient.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Quotation
    {
        public int QuotationId { get; set; }

        public int OrderItemId { get; set; }

        public int DistributorId { get; set; }

        public decimal PricePerUnit { get; set; }

        public int AvailableQuantity { get; set; }

        public int EstimatedDeliveryDays { get; set; }

        public virtual Distributor Distributor { get; set; }

        public virtual OrderItem OrderItem { get; set; }
    }
}
