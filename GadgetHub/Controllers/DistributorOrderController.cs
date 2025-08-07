using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistributorOrderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DistributorOrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DistributorOrder>>> GetAll()
        {
            return await _context.DistributorOrders.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DistributorOrder>> GetById(int id)
        {
            var order = await _context.DistributorOrders.FindAsync(id);
            if (order == null) return NotFound();
            return order;
        }

        [HttpPost]
        public async Task<ActionResult<DistributorOrder>> Create(DistributorOrder order)
        {
            _context.DistributorOrders.Add(order);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, DistributorOrder order)
        {
            if (id != order.Id) return BadRequest();
            _context.Entry(order).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.DistributorOrders.FindAsync(id);
            if (order == null) return NotFound();

            _context.DistributorOrders.Remove(order);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
