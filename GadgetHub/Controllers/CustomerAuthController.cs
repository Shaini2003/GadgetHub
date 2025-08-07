using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerAuthController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public CustomerAuthController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost("register")]
        public IActionResult Register(Customer customerDto)
        {
            if (dbContext.Customers.Any(a => a.Email == customerDto.Email))
            {
                return BadRequest("Email already exists.");
            }

            var customer = new Customer
            {
                Email = customerDto.Email,
                Password = customerDto.Password
            };

            dbContext.Customers.Add(customer);
            dbContext.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPost("login")]
        public IActionResult Login(Customer customerDto)
        {
            var customer = dbContext.Customers.FirstOrDefault
                (a => a.Email == customerDto.Email && a.Password == customerDto.Password);

            if (customer == null)
            {
                return Unauthorized("Invalid credentials.");
            }

            return Ok("Login successful.");
        }
    }
}
