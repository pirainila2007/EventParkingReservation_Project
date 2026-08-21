using EventParkingReservation.DTOs.Venue;
using EventParkingReservation.Models;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VenueController : ControllerBase
    {
        private readonly IVenueService _service;

        public VenueController(IVenueService service)
        {
            _service = service;
        }

        // GET: api/Venue
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var venues = await _service.GetAllAsync();

            return Ok(venues);
        }

        // GET: api/Venue/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var venue = await _service.GetByIdAsync(id);

            if (venue == null)
            {
                return NotFound(new
                {
                    message = "Venue not found"
                });
            }

            return Ok(venue);
        }

        // POST: api/Venue
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateVenueDto dto)
        {
            var venue = new Venue
            {
                VenueName = dto.VenueName,
                Location = dto.Location,
                Capacity = dto.Capacity,
                Description = dto.Description ?? string.Empty,
                Status = "Active"
            };

            await _service.AddAsync(venue);

            return Ok(new
            {
                message = "Venue created successfully"
            });
        }

        // PUT: api/Venue/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            Venue venue)
        {
            if (id != venue.VenueId)
            {
                return BadRequest(new
                {
                    message = "Invalid venue id"
                });
            }

            await _service.UpdateAsync(venue);

            return Ok(new
            {
                message = "Venue updated successfully"
            });
        }

        // DELETE: api/Venue/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);

            return Ok(new
            {
                message = "Venue deleted successfully"
            });
        }

        // GET: api/Venue/search?keyword=hall
        [HttpGet("search")]
        public async Task<IActionResult> Search(string keyword)
        {
            var result = await _service.SearchAsync(keyword);

            return Ok(result);
        }

        // GET: api/Venue/available?date=2026-08-20
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailable(DateOnly date)
        {
            var venues =
                await _service.GetAvailableVenuesAsync(date);

            return Ok(venues);
        }

        // GET: api/Venue/check?id=1&date=2026-08-20
        [HttpGet("check")]
        public async Task<IActionResult> CheckAvailability(
            int id,
            DateOnly date)
        {
            bool available =
                await _service.IsVenueAvailableAsync(
                    id,
                    date);

            return Ok(new
            {
                available
            });
        }
    }
}