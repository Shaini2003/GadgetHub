using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminAuthController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public AdminAuthController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost("register")]
        public IActionResult Register(Admin adminDto)
        {
            if (dbContext.Admins.Any(a => a.Email == adminDto.Email))
            {
                return BadRequest("Email already exists.");
            }

            var admin = new Admin
            {
                Email = adminDto.Email,
                Password = adminDto.Password
            };

            dbContext.Admins.Add(admin);
            dbContext.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPost("login")]
        public IActionResult Login(Admin adminDto)
        {
            var admin = dbContext.Admins.FirstOrDefault
                (a => a.Email == adminDto.Email && a.Password == adminDto.Password);

            if (admin == null)
            {
                return Unauthorized("Invalid credentials.");
            }

            return Ok("Login successful.");
        }
    }
}
