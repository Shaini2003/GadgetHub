using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public OrderItemsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllOrderItems()
        {
            return Ok(dbContext.OrderItems.ToList());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetOrderItemById(int id)
        {
            var item = dbContext.OrderItems.Find(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public IActionResult AddOrderItem(OrderItem model)
        {
            dbContext.OrderItems.Add(model);
            dbContext.SaveChanges();
            return Ok(model);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateOrderItem(int id, [FromBody] OrderItemUpdateDto model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Status))
                return BadRequest("Status is required.");

            var item = dbContext.OrderItems.Find(id);
            if (item == null) return NotFound();

            item.OrderId = model.OrderId;
            item.ProductId = model.ProductId;
            item.Quantity = model.Quantity;
            item.Status = model.Status;

            dbContext.SaveChanges();
            return Ok(item);
        }



        [HttpDelete("{id:int}")]
        public IActionResult DeleteOrderItem(int id)
        {
            var item = dbContext.OrderItems.Find(id);
            if (item == null) return NotFound();

            dbContext.OrderItems.Remove(item);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
