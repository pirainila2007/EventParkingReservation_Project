using EventParkingReservation.DTOs.Notification;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController
        : ControllerBase
    {
        private readonly INotificationService
            _service;

        public NotificationController(
            INotificationService service)
        {
            _service = service;
        }

        // GET: api/Notification
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var notifications =
                await _service.GetAllAsync();

            return Ok(notifications);
        }

        // GET: api/Notification/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult>
            GetById(int id)
        {
            var notification =
                await _service.GetByIdAsync(id);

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
        // api/Notification/customer/1
        [HttpGet("customer/{customerId:int}")]
        public async Task<IActionResult>
            GetByCustomer(int customerId)
        {
            var notifications =
                await _service
                    .GetByCustomerIdAsync(
                        customerId);

            return Ok(notifications);
        }

        // POST: api/Notification
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Create(CreateNotificationDto dto)
        {
            try
            {
                var notification =
                    await _service.AddAsync(dto);

                return Ok(new
                {
                    message =
                        "Notification created successfully",

                    data = notification
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT:
        // api/Notification/5/read
        [HttpPut("{id:int}/read")]
        public async Task<IActionResult>
            MarkAsRead(int id)
        {
            try
            {
                await _service
                    .MarkAsReadAsync(id);

                return Ok(new
                {
                    message =
                        "Notification marked as read"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        // DELETE: api/Notification/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);

                return Ok(new
                {
                    message =
                        "Notification deleted successfully"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }
    }
}