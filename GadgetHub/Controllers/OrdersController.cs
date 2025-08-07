using GadgetHub.Data;
using GadgetHub.DTOs;
using GadgetHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public OrdersController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = dbContext.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ToList();
            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetOrderById(int id)
        {
            var order = dbContext.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null) return NotFound();
            return Ok(order);
        }

       
        [HttpPost]
        public IActionResult AddOrder([FromBody] OrderCreateDTO dto)
        {
            if (dto == null || dto.OrderItems == null || !dto.OrderItems.Any())
                return BadRequest("Invalid order.");

            var order = new Order
            {
                CustomerId = dto.CustomerId,
                OrderDate = DateTime.Now,
                OrderItems = dto.OrderItems.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Status="Pending" //Default Status
                }).ToList()
            };

            dbContext.Orders.Add(order);
            dbContext.SaveChanges();

            return Ok(order);
        }


        [HttpPut("{id:int}")]
        public IActionResult UpdateOrder(int id, Order model)
        {
            var order = dbContext.Orders.Find(id);
            if (order == null) return NotFound();

            order.CustomerId = model.CustomerId;
            order.OrderDate = model.OrderDate;

            dbContext.SaveChanges();
            return Ok(order);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteOrder(int id)
        {
            var order = dbContext.Orders.Find(id);
            if (order == null) return NotFound();

            dbContext.Orders.Remove(order);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
