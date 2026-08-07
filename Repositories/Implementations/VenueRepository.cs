using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class VenueRepository : IVenueRepository
    {
        private readonly ApplicationDbContext _context;


        public VenueRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        // Get all venues
        public async Task<IEnumerable<Venue>> GetAllAsync()
        {
            return await _context.Venues
                .ToListAsync();
        }



        // Get venue by id
        public async Task<Venue?> GetByIdAsync(int id)
        {
            return await _context.Venues
                .Include(v => v.Events)
                .FirstOrDefaultAsync(v => v.VenueId == id);
        }



        // Add new venue
        public async Task AddAsync(Venue venue)
        {
            await _context.Venues.AddAsync(venue);

            await _context.SaveChangesAsync();
        }



        // Update venue details
        public async Task UpdateAsync(Venue venue)
        {
            _context.Venues.Update(venue);

            await _context.SaveChangesAsync();
        }



        // Delete venue
        public async Task DeleteAsync(Venue venue)
        {
            _context.Venues.Remove(venue);

            await _context.SaveChangesAsync();
        }



        // Search venue
        public async Task<IEnumerable<Venue>> SearchAsync(string search)
        {
            return await _context.Venues
                .Where(v =>
                    v.VenueName.Contains(search) ||
                    v.Location.Contains(search))
                .ToListAsync();
        }



        // Check venue availability
        // Prevent double booking
        public async Task<bool> IsVenueAvailableAsync(
            int venueId,
            DateOnly eventDate)
        {
            return !await _context.Events
                .AnyAsync(e =>
                    e.VenueId == venueId &&
                    e.EventDate == eventDate);
        }



        // Get available venues
        public async Task<IEnumerable<Venue>> GetAvailableVenuesAsync(
            DateOnly eventDate)
        {
            var bookedVenueIds = await _context.Events
                .Where(e => e.EventDate == eventDate)
                .Select(e => e.VenueId)
                .ToListAsync();


            return await _context.Venues
                .Where(v => !bookedVenueIds.Contains(v.VenueId))
                .ToListAsync();
        }



        // Check venue exists
        public async Task<bool> ExistsAsync(int venueId)
        {
            return await _context.Venues
                .AnyAsync(v => v.VenueId == venueId);
        }
    }
}