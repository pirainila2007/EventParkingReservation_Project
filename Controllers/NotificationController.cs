using EventParkingReservation.Models;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationController : ControllerBase
    {

        private readonly INotificationService _service;



        public NotificationController(
            INotificationService service)
        {
            _service = service;
        }





        // GET:
        // api/Notification
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {

            var notifications =
                await _service
                .GetAllAsync();


            return Ok(notifications);
        }





        // GET:
        // api/Notification/5
        [HttpGet("{id}")]
        public async Task<IActionResult>
            GetById(
                int id)
        {

            var notification =
                await _service
                .GetByIdAsync(id);



            if (notification == null)
            {
                return NotFound(new
                {
                    message =
                    "Notification not found"
                });
            }



            return Ok(notification);
        }





        // GET:
        // api/Notification/customer/5
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult>
            GetByCustomer(
                int customerId)
        {

            var notifications =
                await _service
                .GetByCustomerAsync(
                    customerId);



            return Ok(notifications);
        }





        // POST:
        // api/Notification
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Create(
                Notification notification)
        {

            await _service
                .AddAsync(notification);



            return Ok(new
            {
                message =
                "Notification created successfully"
            });
        }





        // PUT:
        // api/Notification/5
        [HttpPut("{id}")]
        public async Task<IActionResult>
            Update(
                int id,
                Notification notification)
        {

            if (id != notification.NotificationId)
            {
                return BadRequest(
                    "Invalid notification id");
            }



            await _service
                .UpdateAsync(notification);



            return Ok(new
            {
                message =
                "Notification updated successfully"
            });
        }





        // PUT:
        // api/Notification/read/5
        [HttpPut("read/{id}")]
        public async Task<IActionResult>
            MarkAsRead(
                int id)
        {

            await _service
                .MarkAsReadAsync(id);



            return Ok(new
            {
                message =
                "Notification marked as read"
            });
        }





        // PUT:
        // api/Notification/read-all/5
        [HttpPut("read-all/{customerId}")]
        public async Task<IActionResult>
            MarkAllAsRead(
                int customerId)
        {

            await _service
                .MarkAllAsReadAsync(
                    customerId);



            return Ok(new
            {
                message =
                "All notifications marked as read"
            });
        }





        // GET:
        // api/Notification/unread-count/5
        [HttpGet("unread-count/{customerId}")]
        public async Task<IActionResult>
            UnreadCount(
                int customerId)
        {

            int count =
                await _service
                .GetUnreadCountAsync(
                    customerId);



            return Ok(new
            {
                unreadCount =
                count
            });
        }





        // DELETE:
        // api/Notification/5
        [HttpDelete("{id}")]
        public async Task<IActionResult>
            Delete(
                int id)
        {

            await _service
                .DeleteAsync(id);



            return Ok(new
            {
                message =
                "Notification deleted successfully"
            });
        }
    }
}