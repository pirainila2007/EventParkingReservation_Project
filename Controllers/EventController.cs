using EventParkingReservation.DTOs.Event;
using EventParkingReservation.Models;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {

        private readonly IEventService _service;



        public EventController(
            IEventService service)
        {
            _service = service;
        }





        // GET: api/Event
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var events =
                await _service.GetAllAsync();


            return Ok(events);
        }





        // GET: api/Event/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id)
        {

            var eventData =
                await _service.GetByIdAsync(id);



            if (eventData == null)
            {
                return NotFound(new
                {
                    message =
                    "Event not found"
                });
            }



            return Ok(eventData);
        }





        // POST: api/Event
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            CreateEventDto dto)
        {
            var eventData = new Event
            {
                EventName = dto.EventName,
                EventDate = dto.EventDate,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Description = dto.Description,
                TicketPrice = dto.TicketPrice,
                ParkingFee = dto.ParkingFee,
                Capacity = dto.Capacity,
                VenueId = dto.VenueId,
                CategoryId = dto.CategoryId
            };

            await _service.AddAsync(eventData);

            return Ok(new
            {
                message = "Event created successfully"
            });
        }




        // PUT: api/Event/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            Event eventData)
        {

            if (id != eventData.EventId)
            {
                return BadRequest(
                    "Invalid event id");
            }



            await _service.UpdateAsync(eventData);



            return Ok(new
            {
                message =
                "Event updated successfully"
            });
        }





        // DELETE: api/Event/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            int id)
        {

            await _service.DeleteAsync(id);



            return Ok(new
            {
                message =
                "Event deleted successfully"
            });
        }





        // GET:
        // api/Event/search?keyword=concert
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            string keyword)
        {

            var result =
                await _service.SearchAsync(keyword);



            return Ok(result);
        }





        // GET:
        // api/Event/category/5
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult>
            GetByCategory(
                int categoryId)
        {

            var result =
                await _service
                .GetByCategoryAsync(categoryId);



            return Ok(result);
        }





        // GET:
        // api/Event/venue/5
        [HttpGet("venue/{venueId}")]
        public async Task<IActionResult>
            GetByVenue(
                int venueId)
        {

            var result =
                await _service
                .GetByVenueAsync(venueId);



            return Ok(result);
        }





        // GET:
        // api/Event/date?date=2026-08-01
        [HttpGet("date")]
        public async Task<IActionResult>
            GetByDate(
                DateOnly date)
        {

            var result =
                await _service
                .GetByDateAsync(date);



            return Ok(result);
        }





        // GET:
        // api/Event/upcoming
        [HttpGet("upcoming")]
        public async Task<IActionResult>
            UpcomingEvents()
        {

            var result =
                await _service
                .GetUpcomingEventsAsync();



            return Ok(result);
        }
    }
}