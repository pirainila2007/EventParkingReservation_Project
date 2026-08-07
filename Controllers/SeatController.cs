using EventParkingReservation.Models;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeatController : ControllerBase
    {
        private readonly ISeatService _service;



        public SeatController(
            ISeatService service)
        {
            _service = service;
        }





        // GET: api/Seat
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var seats =
                await _service.GetAllAsync();


            return Ok(seats);
        }





        // GET: api/Seat/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id)
        {

            var seat =
                await _service.GetByIdAsync(id);



            if (seat == null)
            {
                return NotFound(new
                {
                    message =
                    "Seat not found"
                });
            }



            return Ok(seat);
        }





        // GET:
        // api/Seat/event/5
        [HttpGet("event/{eventId}")]
        public async Task<IActionResult>
            GetByEvent(
                int eventId)
        {

            var seats =
                await _service
                .GetByEventAsync(eventId);



            return Ok(seats);
        }





        // GET:
        // api/Seat/available/5
        [HttpGet("available/{eventId}")]
        public async Task<IActionResult>
            GetAvailableSeats(
                int eventId)
        {

            var seats =
                await _service
                .GetAvailableSeatsAsync(eventId);



            return Ok(seats);
        }





        // POST:
        // api/Seat
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Create(
                Seat seat)
        {

            await _service
                .AddAsync(seat);



            return Ok(new
            {
                message =
                "Seat created successfully"
            });
        }





        // POST:
        // api/Seat/bulk
        [HttpPost("bulk")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            CreateMultiple(
                IEnumerable<Seat> seats)
        {

            await _service
                .AddRangeAsync(seats);



            return Ok(new
            {
                message =
                "Seats created successfully"
            });
        }





        // PUT:
        // api/Seat/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Update(
                int id,
                Seat seat)
        {

            if (id != seat.SeatId)
            {
                return BadRequest(
                    "Invalid seat id");
            }



            await _service
                .UpdateAsync(seat);



            return Ok(new
            {
                message =
                "Seat updated successfully"
            });
        }





        // PUT:
        // api/Seat/status/5?status=Reserved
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
                "Seat status updated"
            });
        }





        // GET:
        // api/Seat/check/5
        [HttpGet("check/{id}")]
        public async Task<IActionResult>
            CheckAvailability(
                int id)
        {

            bool available =
                await _service
                .IsSeatAvailableAsync(id);



            return Ok(new
            {
                available
            });
        }





        // GET:
        // api/Seat/count/5
        [HttpGet("count/{eventId}")]
        public async Task<IActionResult>
            CountAvailable(
                int eventId)
        {

            int count =
                await _service
                .CountAvailableSeatsAsync(eventId);



            return Ok(new
            {
                availableSeats = count
            });
        }





        // DELETE:
        // api/Seat/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Delete(
                int id)
        {

            await _service
                .DeleteAsync(id);



            return Ok(new
            {
                message =
                "Seat deleted successfully"
            });
        }
    }
}