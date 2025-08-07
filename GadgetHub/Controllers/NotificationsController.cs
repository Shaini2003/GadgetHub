using GadgetHub.Data;
using GadgetHub.DTOs;
using GadgetHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public NotificationsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllNotifications()
        {
            return Ok(dbContext.Notifications.ToList());
        }

        [HttpGet("customer/{customerId:int}")]
        public IActionResult GetNotificationsByCustomer(int customerId)
        {
            var notifications = dbContext.Notifications
                .Where(n => n.CustomerId == customerId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
            return Ok(notifications);
        }

        [HttpPost]
        public IActionResult AddNotification([FromBody] NotificationCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var notification = new Notification
            {
                Title = dto.Title,
                Message = dto.Message,
                CustomerId = dto.CustomerId,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            dbContext.Notifications.Add(notification);
            dbContext.SaveChanges();

            return Ok(notification);
        }

        [HttpPut("{id:int}/mark-read")]
        public IActionResult MarkNotificationAsRead(int id)
        {
            var notif = dbContext.Notifications.Find(id);
            if (notif == null) return NotFound();

            notif.IsRead = true;
            dbContext.SaveChanges();
            return Ok(notif);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteNotification(int id)
        {
            var notif = dbContext.Notifications.Find(id);
            if (notif == null) return NotFound();

            dbContext.Notifications.Remove(notif);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
