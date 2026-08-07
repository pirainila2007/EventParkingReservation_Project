using EventParkingReservation.DTOs.Booking;
using EventParkingReservation.Models;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _service;


        public BookingController(
            IBookingService service)
        {
            _service = service;
        }



        // =====================================================
        // ADMIN : Get All Bookings
        // GET api/Booking
        // =====================================================
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var bookings =
                await _service.GetAllAsync();

            return Ok(bookings);
        }




        // =====================================================
        // Get Booking By Id
        // GET api/Booking/5
        // ADMIN + CUSTOMER
        // =====================================================
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetById(
            int id)
        {
            var booking =
                await _service.GetByIdAsync(id);


            if (booking == null)
            {
                return NotFound(new
                {
                    message = "Booking not found"
                });
            }


            return Ok(booking);
        }





        // =====================================================
        // Customer Booking History
        // GET api/Booking/customer/5
        // =====================================================
        [HttpGet("customer/{customerId}")]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> GetByCustomer(
            int customerId)
        {
            var bookings =
                await _service
                .GetByCustomerAsync(customerId);


            return Ok(bookings);
        }





        // =====================================================
        // Event Wise Booking
        // GET api/Booking/event/5
        // =====================================================
        [HttpGet("event/{eventId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByEvent(
            int eventId)
        {
            var bookings =
                await _service
                .GetByEventAsync(eventId);


            return Ok(bookings);
        }





        // =====================================================
        // CREATE BOOKING
        // POST api/Booking
        // Customer + Admin
        // =====================================================
        [HttpPost]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> Create(
            CreateBookingDto dto)
        {

            var booking =
                await _service
                .CreateBookingAsync(dto);



            return Ok(new
            {
                message = "Booking created successfully",
                data = booking
            });
        }





        // =====================================================
        // UPDATE BOOKING
        // PUT api/Booking/5
        // Admin
        // =====================================================
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            Booking booking)
        {

            if (id != booking.BookingId)
            {
                return BadRequest(new
                {
                    message = "Invalid booking id"
                });
            }


            await _service
                .UpdateAsync(booking);



            return Ok(new
            {
                message =
                "Booking updated successfully"
            });
        }





        // =====================================================
        // CONFIRM BOOKING
        // PUT api/Booking/confirm/5
        // Admin
        // =====================================================
        [HttpPut("confirm/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Confirm(
            int id)
        {

            await _service
                .ConfirmAsync(id);



            return Ok(new
            {
                message =
                "Booking confirmed"
            });
        }





        // =====================================================
        // CANCEL BOOKING
        // PUT api/Booking/cancel/5
        // Customer + Admin
        // =====================================================
        [HttpPut("cancel/{id}")]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> Cancel(
            int id)
        {

            await _service
                .CancelAsync(id);



            return Ok(new
            {
                message =
                "Booking cancelled"
            });
        }





        // =====================================================
        // BOOKING HISTORY
        // GET api/Booking/history/5
        // Customer
        // =====================================================
        [HttpGet("history/{customerId}")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> History(
            int customerId)
        {

            var history =
                await _service
                .GetHistoryAsync(customerId);



            return Ok(history);
        }





        // =====================================================
        // DELETE BOOKING
        // DELETE api/Booking/5
        // Admin
        // =====================================================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            int id)
        {

            await _service
                .DeleteAsync(id);



            return Ok(new
            {
                message =
                "Booking deleted successfully"
            });
        }

    }
}