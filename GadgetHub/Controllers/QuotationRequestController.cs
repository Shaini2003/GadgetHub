using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuotationRequestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public QuotationRequestController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuotationRequest>>> GetAll()
        {
            return await _context.QuotationRequests.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QuotationRequest>> GetById(int id)
        {
            var request = await _context.QuotationRequests.FindAsync(id);
            if (request == null) return NotFound();
            return request;
        }

        [HttpPost]
        public async Task<ActionResult<QuotationRequest>> Create(QuotationRequest request)
        {
            _context.QuotationRequests.Add(request);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, QuotationRequest request)
        {
            if (id != request.Id) return BadRequest();
            _context.Entry(request).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _context.QuotationRequests.FindAsync(id);
            if (request == null) return NotFound();

            _context.QuotationRequests.Remove(request);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
