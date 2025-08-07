using System;
using System.Collections.Generic;

namespace Customer_Web.ViewModels { 

public class OrderCreateDTO
{
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public List<OrderItemDTO> OrderItems { get; set; }
}

public class OrderItemDTO
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
}