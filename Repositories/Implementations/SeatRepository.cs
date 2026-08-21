using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class SeatRepository : ISeatRepository
    {
        private readonly ApplicationDbContext _context;

        public SeatRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }


        // ==========================================
        // Get Seats By Event
        // ==========================================

        public async Task<IEnumerable<Seat>>
            GetByEventIdAsync(int eventId)
        {
            return await _context.Seats
                .AsNoTracking()
                .Where(s => s.EventId == eventId)
                .OrderBy(s => s.SeatNumber)
                .ToListAsync();
        }


        // ==========================================
        // Get Seat By Id
        // ==========================================

        public async Task<Seat?>
            GetByIdAsync(int seatId)
        {
            return await _context.Seats
                .FirstOrDefaultAsync(
                    s => s.SeatId == seatId);
        }


        // ==========================================
        // Get Event
        // ==========================================

        public async Task<Event?>
            GetEventByIdAsync(int eventId)
        {
            return await _context.Events
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    e => e.EventId == eventId);
        }


        // ==========================================
        // Check Duplicate Seat Number
        // ==========================================

        public async Task<bool>
            SeatNumberExistsAsync(
                int eventId,
                string seatNumber,
                int? excludeSeatId = null)
        {
            var query = _context.Seats
                .Where(s =>
                    s.EventId == eventId &&
                    s.SeatNumber == seatNumber);

            if (excludeSeatId.HasValue)
            {
                query = query.Where(
                    s => s.SeatId != excludeSeatId.Value);
            }

            return await query.AnyAsync();
        }


        // ==========================================
        // Count Seats In Event
        // ==========================================

        public async Task<int>
            CountByEventAsync(int eventId)
        {
            return await _context.Seats
                .CountAsync(
                    s => s.EventId == eventId);
        }


        // ==========================================
        // Check Seat Has Booking
        // ==========================================

        public async Task<bool>
            HasBookingsAsync(int seatId)
        {
            return await _context.BookingSeats
                .AnyAsync(
                    bs => bs.SeatId == seatId);
        }


        // ==========================================
        // Add Seat
        // ==========================================

        public async Task AddAsync(Seat seat)
        {
            await _context.Seats
                .AddAsync(seat);

            await _context.SaveChangesAsync();
        }


        // ==========================================
        // Update Seat
        // ==========================================

        public async Task UpdateAsync(Seat seat)
        {
            _context.Seats.Update(seat);

            await _context.SaveChangesAsync();
        }


        // ==========================================
        // Delete Seat
        // ==========================================

        public async Task DeleteAsync(Seat seat)
        {
            _context.Seats.Remove(seat);

            await _context.SaveChangesAsync();
        }
    }
}