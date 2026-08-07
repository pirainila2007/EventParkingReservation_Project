using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationDbContext _context;


        public BookingRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        // Get all bookings
        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Event)
                .Include(b => b.BookingSeats)
                .Include(b => b.Payment)
                .ToListAsync();
        }



        // Get booking by id
        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Event)
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.Seat)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b =>
                    b.BookingId == id);
        }



        // Get customer bookings
        public async Task<IEnumerable<Booking>>
            GetByCustomerAsync(int customerId)
        {
            return await _context.Bookings
                .Where(b =>
                    b.CustomerId == customerId)
                .Include(b => b.Event)
                .Include(b => b.Payment)
                .ToListAsync();
        }



        // Get event bookings
        public async Task<IEnumerable<Booking>>
            GetByEventAsync(int eventId)
        {
            return await _context.Bookings
                .Where(b =>
                    b.EventId == eventId)
                .Include(b => b.Customer)
                .Include(b => b.BookingSeats)
                .ToListAsync();
        }



        // Create booking
        public async Task AddAsync(Booking booking)
        {
            await _context.Bookings
                .AddAsync(booking);

            await _context.SaveChangesAsync();
        }



        // Update booking
        public async Task UpdateAsync(
            Booking booking)
        {
            _context.Bookings
                .Update(booking);

            await _context.SaveChangesAsync();
        }



        // Confirm booking
        public async Task ConfirmAsync(
            int bookingId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b =>
                    b.BookingId == bookingId);


            if (booking != null)
            {
                booking.Status = "Confirmed";

                _context.Bookings.Update(booking);

                await _context.SaveChangesAsync();
            }
        }



        // Cancel booking
        public async Task CancelAsync(
            int bookingId)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b =>
                    b.BookingId == bookingId);


            if (booking != null)
            {
                booking.Status = "Cancelled";

                _context.Bookings.Update(booking);

                await _context.SaveChangesAsync();
            }
        }



        // Delete booking
        public async Task DeleteAsync(
            Booking booking)
        {
            _context.Bookings
                .Remove(booking);

            await _context.SaveChangesAsync();
        }



        // Check booking exists
        public async Task<bool> ExistsAsync(
            int bookingId)
        {
            return await _context.Bookings
                .AnyAsync(b =>
                    b.BookingId == bookingId);
        }



        // Check duplicate booking
        public async Task<bool>
            HasExistingBookingAsync(
                int customerId,
                int eventId)
        {
            return await _context.Bookings
                .AnyAsync(b =>
                    b.CustomerId == customerId &&
                    b.EventId == eventId &&
                    b.Status != "Cancelled");
        }



        // Booking history
        public async Task<IEnumerable<Booking>>
            GetHistoryAsync(int customerId)
        {
            return await _context.Bookings
                .Where(b =>
                    b.CustomerId == customerId)
                .OrderByDescending(b =>
                    b.BookingDate)
                .Include(b => b.Event)
                .ToListAsync();
        }



        // Count bookings
        public async Task<int> CountAsync()
        {
            return await _context.Bookings
                .CountAsync();
        }
    }
}