using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class PaymentRepository
        : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // GET ALL PAYMENTS
        // ==========================================

        public async Task<IEnumerable<Payment>>
            GetAllAsync()
        {
            return await _context.Payments
                .AsNoTracking()
                .OrderByDescending(
                    p => p.PaymentDate)
                .ToListAsync();
        }

        // ==========================================
        // GET PAYMENT BY ID
        // ==========================================

        public async Task<Payment?>
            GetByIdAsync(int id)
        {
            return await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    p => p.PaymentId == id);
        }

        // ==========================================
        // GET PAYMENT BY BOOKING
        // ==========================================

        public async Task<Payment?>
            GetByBookingIdAsync(
                int bookingId)
        {
            return await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    p => p.BookingId == bookingId);
        }

        // ==========================================
        // GET BOOKING
        // ==========================================

        public async Task<Booking?>
            GetBookingByIdAsync(
                int bookingId)
        {
            // Do NOT use AsNoTracking here.
            // Booking status will be updated during payment.

            return await _context.Bookings
                .FirstOrDefaultAsync(
                    b => b.BookingId == bookingId);
        }

        // ==========================================
        // ADD PAYMENT
        // ==========================================

        public async Task AddAsync(
            Payment payment)
        {
            await _context.Payments
                .AddAsync(payment);

            await _context.SaveChangesAsync();
        }
    }
}