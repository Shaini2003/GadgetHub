using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuotationsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public QuotationsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllQuotations()
        {
            return Ok(dbContext.Quotations.ToList());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetQuotationById(int id)
        {
            var quote = dbContext.Quotations.Find(id);
            if (quote == null) return NotFound();
            return Ok(quote);
        }

        [HttpPost]
        public IActionResult AddQuotation(Quotation model)
        {
            dbContext.Quotations.Add(model);
            dbContext.SaveChanges();
            return Ok(model);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateQuotation(int id, Quotation model)
        {
            var quote = dbContext.Quotations.Find(id);
            if (quote == null) return NotFound();

            quote.DistributorId = model.DistributorId;
            quote.OrderItemId = model.OrderItemId;
            quote.PricePerUnit = model.PricePerUnit;
            quote.AvailableQuantity = model.AvailableQuantity;
            quote.EstimatedDeliveryDays = model.EstimatedDeliveryDays;

            dbContext.SaveChanges();
            return Ok(quote);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteQuotation(int id)
        {
            var quote = dbContext.Quotations.Find(id);
            if (quote == null) return NotFound();

            dbContext.Quotations.Remove(quote);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
