using EventParkingReservation.DTOs.Payment;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController
        : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentController(
            IPaymentService service)
        {
            _service = service;
        }

        // ==========================================
        // GET: api/Payment
        // ADMIN ONLY
        // ==========================================

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            GetAll()
        {
            var payments =
                await _service.GetAllAsync();

            return Ok(payments);
        }

        // ==========================================
        // GET: api/Payment/1
        // ==========================================

        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult>
            GetById(int id)
        {
            var payment =
                await _service
                    .GetByIdAsync(id);

            if (payment == null)
            {
                return NotFound(new
                {
                    message =
                        "Payment not found"
                });
            }

            return Ok(payment);
        }

        // ==========================================
        // POST: api/Payment
        // ==========================================

        [HttpPost]
        [Authorize]
        public async Task<IActionResult>
            Create(CreatePaymentDto dto)
        {
            try
            {
                var payment =
                    await _service
                        .AddAsync(dto);

                return Ok(new
                {
                    message =
                        "Payment completed successfully",

                    data = payment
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
    }
}