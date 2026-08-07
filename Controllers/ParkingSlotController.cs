using EventParkingReservation.Models;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParkingSlotController : ControllerBase
    {

        private readonly IParkingSlotService _service;



        public ParkingSlotController(
            IParkingSlotService service)
        {
            _service = service;
        }





        // GET: api/ParkingSlot
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var slots =
                await _service.GetAllAsync();


            return Ok(slots);
        }





        // GET: api/ParkingSlot/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id)
        {

            var slot =
                await _service
                .GetByIdAsync(id);



            if (slot == null)
            {
                return NotFound(new
                {
                    message =
                    "Parking slot not found"
                });
            }



            return Ok(slot);
        }





        // GET:
        // api/ParkingSlot/event/5
        [HttpGet("event/{eventId}")]
        public async Task<IActionResult>
            GetByEvent(
                int eventId)
        {

            var slots =
                await _service
                .GetByEventAsync(eventId);



            return Ok(slots);
        }





        // GET:
        // api/ParkingSlot/available/5
        [HttpGet("available/{eventId}")]
        public async Task<IActionResult>
            GetAvailableSlots(
                int eventId)
        {

            var slots =
                await _service
                .GetAvailableSlotsAsync(
                    eventId);



            return Ok(slots);
        }





        // POST:
        // api/ParkingSlot
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Create(
                ParkingSlot slot)
        {

            await _service
                .AddAsync(slot);



            return Ok(new
            {
                message =
                "Parking slot created successfully"
            });
        }





        // POST:
        // api/ParkingSlot/bulk
        [HttpPost("bulk")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            CreateMultiple(
                IEnumerable<ParkingSlot> slots)
        {

            await _service
                .AddRangeAsync(slots);



            return Ok(new
            {
                message =
                "Parking slots created successfully"
            });
        }





        // PUT:
        // api/ParkingSlot/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Update(
                int id,
                ParkingSlot slot)
        {

            if (id != slot.ParkingSlotId)
            {
                return BadRequest(
                    "Invalid parking slot id");
            }



            await _service
                .UpdateAsync(slot);



            return Ok(new
            {
                message =
                "Parking slot updated successfully"
            });
        }





        // PUT:
        // api/ParkingSlot/reserve/5
        [HttpPut("reserve/{id}")]
        public async Task<IActionResult>
            Reserve(
                int id)
        {

            await _service
                .ReserveAsync(id);



            return Ok(new
            {
                message =
                "Parking slot reserved"
            });
        }





        // PUT:
        // api/ParkingSlot/release/5
        [HttpPut("release/{id}")]
        public async Task<IActionResult>
            Release(
                int id)
        {

            await _service
                .ReleaseAsync(id);



            return Ok(new
            {
                message =
                "Parking slot released"
            });
        }





        // GET:
        // api/ParkingSlot/check/5
        [HttpGet("check/{id}")]
        public async Task<IActionResult>
            CheckAvailability(
                int id)
        {

            bool available =
                await _service
                .IsAvailableAsync(id);



            return Ok(new
            {
                available
            });
        }





        // GET:
        // api/ParkingSlot/count/5
        [HttpGet("count/{eventId}")]
        public async Task<IActionResult>
            CountAvailable(
                int eventId)
        {

            int count =
                await _service
                .CountAvailableSlotsAsync(
                    eventId);



            return Ok(new
            {
                availableSlots = count
            });
        }





        // DELETE:
        // api/ParkingSlot/5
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
                "Parking slot deleted successfully"
            });
        }
    }
}