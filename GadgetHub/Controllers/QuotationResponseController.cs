using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuotationResponseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public QuotationResponseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuotationResponse>>> GetAll()
        {
            return await _context.QuotationResponses.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QuotationResponse>> GetById(int id)
        {
            var response = await _context.QuotationResponses.FindAsync(id);
            if (response == null) return NotFound();
            return response;
        }

        [HttpPost]
        public async Task<ActionResult<QuotationResponse>> Create(QuotationResponse response)
        {
            _context.QuotationResponses.Add(response);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, QuotationResponse response)
        {
            if (id != response.Id) return BadRequest();
            _context.Entry(response).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _context.QuotationResponses.FindAsync(id);
            if (response == null) return NotFound();

            _context.QuotationResponses.Remove(response);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
