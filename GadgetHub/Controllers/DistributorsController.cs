using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistributorsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public DistributorsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllDistributors()
        {
            return Ok(dbContext.Distributors.ToList());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetDistributorById(int id)
        {
            var dist = dbContext.Distributors.Find(id);
            if (dist == null) return NotFound();
            return Ok(dist);
        }

        [HttpPost]
        public IActionResult AddDistributor(Distributor model)
        {
            dbContext.Distributors.Add(model);
            dbContext.SaveChanges();
            return Ok(model);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateDistributor(int id, Distributor model)
        {
            var dist = dbContext.Distributors.Find(id);
            if (dist == null) return NotFound();

            dist.Name = model.Name;
            dist.Email = model.Email;
            dist.Phone = model.Phone;

            dbContext.SaveChanges();
            return Ok(dist);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteDistributor(int id)
        {
            var dist = dbContext.Distributors.Find(id);
            if (dist == null) return NotFound();

            dbContext.Distributors.Remove(dist);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
