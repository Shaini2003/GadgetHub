using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public AdminsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllAdmins()
        {
            var allAdmins = dbContext.Admins.ToList();
            return Ok(allAdmins);
        }

        [HttpGet]
        [Route("{Id:int}")]

        public IActionResult GetAdminById(int Id)
        {
            var admin = dbContext.Admins.Find(Id);

            if (admin is null)
            {
                return NotFound();
            }
            return Ok(admin);
        }


        [HttpPost]
        public IActionResult AddAdmin(Admin addAdminDto)
        {
            var adminEntity = new Admin()
            {
                Name=addAdminDto.Name,
                Username = addAdminDto.Username,
                Email = addAdminDto.Email,
                Password = addAdminDto.Password,
                Role=addAdminDto.Role


            };
            dbContext.Admins.Add(adminEntity);
            dbContext.SaveChanges();

            return Ok(adminEntity);
        }

        [HttpPut("{Id:int}")]
        public IActionResult UpdateAdmin(int Id, Admin updateadminDto)
        {
            var admin = dbContext.Admins.Find(Id);
            if (admin is null)
            {
                return NotFound();
            }

            admin.Name = updateadminDto.Name;
            admin.Username = updateadminDto.Username;
            admin.Email = updateadminDto.Email;
            admin.Password = updateadminDto.Password;
            admin.Role = updateadminDto.Role;

            dbContext.SaveChanges();

            return Ok(admin);
        }


        [HttpDelete]
        [Route("{Id:int}")]
        public IActionResult DeleteAdmin(int Id)
        {
            var admin = dbContext.Admins.Find(Id);
            if (admin is null)
            {
                return NotFound();
            }
            dbContext.Admins.Remove(admin);
            dbContext.SaveChanges();

            return Ok();
        }
    }
}
