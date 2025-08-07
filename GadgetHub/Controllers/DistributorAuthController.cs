using GadgetHub.Data;
using GadgetHub.DTOs;
using GadgetHub.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CozyComfort_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistributorAuthController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public DistributorAuthController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost("register")]
        public IActionResult Register(Distributor distributorDto)
        {
            if (dbContext.Distributors.Any(a => a.Email == distributorDto.Email))
            {
                return BadRequest("Email already exists.");
            }

            var distributor = new Distributor
            {
                Email = distributorDto.Email,
                Password = distributorDto.Password
            };

            dbContext.Distributors.Add(distributor);
            dbContext.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest loginRequest)
        {
            var distributor = dbContext.Distributors
                .FirstOrDefault(a => a.Email == loginRequest.Email && a.Password == loginRequest.Password);

            if (distributor == null)
            {
                return Unauthorized("Invalid credentials.");
            }

            return Ok("Login successful.");
        }

    }
}
