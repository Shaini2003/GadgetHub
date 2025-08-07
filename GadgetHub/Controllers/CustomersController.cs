using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public CustomersController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllCustomers()
        {
            return Ok(dbContext.Customers.ToList());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetCustomerById(int id)
        {
            var customer = dbContext.Customers.Find(id);
            if (customer == null) return NotFound();
            return Ok(customer);
        }

        [HttpPost]
        public IActionResult AddCustomer(Customer model)
        {
            dbContext.Customers.Add(model);
            dbContext.SaveChanges();
            return Ok(model);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateCustomer(int id, Customer model)
        {
            var customer = dbContext.Customers.Find(id);
            if (customer == null) return NotFound();

            customer.Name = model.Name;
            customer.Email = model.Email;
            customer.Phone = model.Phone;

            dbContext.SaveChanges();
            return Ok(customer);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteCustomer(int id)
        {
            var customer = dbContext.Customers.Find(id);
            if (customer == null) return NotFound();

            dbContext.Customers.Remove(customer);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
