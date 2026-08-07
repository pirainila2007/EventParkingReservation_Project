using EventParkingReservation.Models;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {

        private readonly IPaymentService _service;



        public PaymentController(
            IPaymentService service)
        {
            _service = service;
        }





        // GET: api/Payment
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {

            var payments =
                await _service
                .GetAllAsync();


            return Ok(payments);
        }





        // GET:
        // api/Payment/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id)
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





        // GET:
        // api/Payment/booking/5
        [HttpGet("booking/{bookingId}")]
        public async Task<IActionResult>
            GetByBooking(
                int bookingId)
        {

            var payment =
                await _service
                .GetByBookingIdAsync(
                    bookingId);



            return Ok(payment);
        }





        // POST:
        // api/Payment
        [HttpPost]
        public async Task<IActionResult>
            Create(
                Payment payment)
        {

            await _service
                .AddAsync(payment);



            return Ok(new
            {
                message =
                "Payment created successfully"
            });
        }





        // PUT:
        // api/Payment/5
        [HttpPut("{id}")]
        public async Task<IActionResult>
            Update(
                int id,
                Payment payment)
        {

            if (id != payment.PaymentId)
            {
                return BadRequest(
                    "Invalid payment id");
            }



            await _service
                .UpdateAsync(payment);



            return Ok(new
            {
                message =
                "Payment updated successfully"
            });
        }





        // PUT:
        // api/Payment/status/5?status=Completed
        [HttpPut("status/{id}")]
        public async Task<IActionResult>
            UpdateStatus(
                int id,
                string status)
        {

            await _service
                .UpdateStatusAsync(
                    id,
                    status);



            return Ok(new
            {
                message =
                "Payment status updated"
            });
        }





        // PUT:
        // api/Payment/complete/5
        [HttpPut("complete/{id}")]
        public async Task<IActionResult>
            Complete(
                int id)
        {

            await _service
                .CompleteAsync(id);



            return Ok(new
            {
                message =
                "Payment completed"
            });
        }





        // PUT:
        // api/Payment/refund/5
        [HttpPut("refund/{id}")]
        public async Task<IActionResult>
            Refund(
                int id)
        {

            await _service
                .RefundAsync(id);



            return Ok(new
            {
                message =
                "Payment refunded"
            });
        }





        // GET:
        // api/Payment/check/booking/5
        [HttpGet("check/booking/{bookingId}")]
        public async Task<IActionResult>
            CheckPayment(
                int bookingId)
        {

            bool completed =
                await _service
                .IsPaymentCompletedAsync(
                    bookingId);



            return Ok(new
            {
                paymentCompleted =
                completed
            });
        }





        // GET:
        // api/Payment/history/customer/5
        [HttpGet("history/customer/{customerId}")]
        public async Task<IActionResult>
            History(
                int customerId)
        {

            var history =
                await _service
                .GetPaymentHistoryAsync(
                    customerId);



            return Ok(history);
        }
    }
}