using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class SeatRepository : ISeatRepository
    {
        private readonly ApplicationDbContext _context;


        public SeatRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        // Get all seats
        public async Task<IEnumerable<Seat>> GetAllAsync()
        {
            return await _context.Seats
                .Include(s => s.Event)
                .ToListAsync();
        }



        // Get seat by id
        public async Task<Seat?> GetByIdAsync(int id)
        {
            return await _context.Seats
                .Include(s => s.Event)
                .FirstOrDefaultAsync(s =>
                    s.SeatId == id);
        }



        // Get seats by event
        public async Task<IEnumerable<Seat>>
            GetByEventAsync(int eventId)
        {
            return await _context.Seats
                .Where(s =>
                    s.EventId == eventId)
                .OrderBy(s =>
                    s.SeatNumber)
                .ToListAsync();
        }



        // Get available seats
        public async Task<IEnumerable<Seat>>
            GetAvailableSeatsAsync(int eventId)
        {
            return await _context.Seats
                .Where(s =>
                    s.EventId == eventId &&
                    s.Status == "Available")
                .ToListAsync();
        }



        // Add new seat
        public async Task AddAsync(Seat seat)
        {
            await _context.Seats
                .AddAsync(seat);

            await _context.SaveChangesAsync();
        }



        // Add multiple seats
        public async Task AddRangeAsync(
            IEnumerable<Seat> seats)
        {
            await _context.Seats
                .AddRangeAsync(seats);

            await _context.SaveChangesAsync();
        }



        // Update seat
        public async Task UpdateAsync(Seat seat)
        {
            _context.Seats
                .Update(seat);

            await _context.SaveChangesAsync();
        }



        // Update seat status
        public async Task UpdateStatusAsync(
            int seatId,
            string status)
        {
            var seat = await _context.Seats
                .FirstOrDefaultAsync(s =>
                    s.SeatId == seatId);


            if (seat != null)
            {
                seat.Status = status;

                _context.Seats.Update(seat);

                await _context.SaveChangesAsync();
            }
        }



        // Delete seat
        public async Task DeleteAsync(Seat seat)
        {
            _context.Seats
                .Remove(seat);

            await _context.SaveChangesAsync();
        }



        // Check seat exists
        public async Task<bool> ExistsAsync(int seatId)
        {
            return await _context.Seats
                .AnyAsync(s =>
                    s.SeatId == seatId);
        }



        // Check seat availability
        public async Task<bool>
            IsSeatAvailableAsync(int seatId)
        {
            return await _context.Seats
                .AnyAsync(s =>
                    s.SeatId == seatId &&
                    s.Status == "Available");
        }



        // Count available seats
        public async Task<int>
            CountAvailableSeatsAsync(int eventId)
        {
            return await _context.Seats
                .CountAsync(s =>
                    s.EventId == eventId &&
                    s.Status == "Available");
        }
    }
}