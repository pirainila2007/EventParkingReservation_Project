using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class EventRepository : IEventRepository
    {
        private readonly ApplicationDbContext _context;


        public EventRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        // Get all events
        public async Task<IEnumerable<Event>> GetAllAsync()
        {
            return await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .ToListAsync();
        }



        // Get event by id
        public async Task<Event?> GetByIdAsync(int id)
        {
            return await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.EventId == id);
        }



        // Create event
        public async Task AddAsync(Event eventEntity)
        {
            await _context.Events
                .AddAsync(eventEntity);

            await _context.SaveChangesAsync();
        }



        // Update event
        public async Task UpdateAsync(Event eventEntity)
        {
            _context.Events
                .Update(eventEntity);

            await _context.SaveChangesAsync();
        }



        // Delete event
        public async Task DeleteAsync(Event eventEntity)
        {
            _context.Events
                .Remove(eventEntity);

            await _context.SaveChangesAsync();
        }



        // Search events
        public async Task<IEnumerable<Event>> SearchAsync(string search)
        {
            return await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .Where(e =>
                    e.EventName.Contains(search) ||
                    e.Description.Contains(search))
                .ToListAsync();
        }



        // Get events by category
        public async Task<IEnumerable<Event>>
            GetByCategoryAsync(int categoryId)
        {
            return await _context.Events
                .Where(e =>
                    e.CategoryId == categoryId)
                .Include(e => e.Venue)
                .ToListAsync();
        }



        // Get events by venue
        public async Task<IEnumerable<Event>>
            GetByVenueAsync(int venueId)
        {
            return await _context.Events
                .Where(e =>
                    e.VenueId == venueId)
                .Include(e => e.Category)
                .ToListAsync();
        }



        // Filter events by date
        public async Task<IEnumerable<Event>>
            GetByDateAsync(DateOnly date)
        {
            return await _context.Events
                .Where(e =>
                    e.EventDate == date)
                .Include(e => e.Venue)
                .ToListAsync();
        }



        // Upcoming events
        public async Task<IEnumerable<Event>>
            GetUpcomingEventsAsync()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return await _context.Events
                .Where(e =>
                    e.EventDate >= today)
                .OrderBy(e =>
                    e.EventDate)
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .ToListAsync();
        }



        // Check event exists
        public async Task<bool> ExistsAsync(int eventId)
        {
            return await _context.Events
                .AnyAsync(e =>
                    e.EventId == eventId);
        }



        // Check venue already has event
        public async Task<bool>
            IsEventAvailableAsync(
                int venueId,
                DateOnly eventDate)
        {
            return !await _context.Events
                .AnyAsync(e =>
                    e.VenueId == venueId &&
                    e.EventDate == eventDate);
        }



        // Count events
        public async Task<int> CountAsync()
        {
            return await _context.Events
                .CountAsync();
        }
    }
}