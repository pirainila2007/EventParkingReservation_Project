using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly ApplicationDbContext _context;


        public PaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }



        // Get all payments
        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.Customer)
                .ToListAsync();
        }



        // Get payment by id
        public async Task<Payment?> GetByIdAsync(int id)
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .FirstOrDefaultAsync(p =>
                    p.PaymentId == id);
        }



        // Get payment by booking
        public async Task<Payment?>
            GetByBookingIdAsync(int bookingId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p =>
                    p.BookingId == bookingId);
        }



        // Create payment
        public async Task AddAsync(
            Payment payment)
        {
            await _context.Payments
                .AddAsync(payment);

            await _context.SaveChangesAsync();
        }



        // Update payment
        public async Task UpdateAsync(
            Payment payment)
        {
            _context.Payments
                .Update(payment);

            await _context.SaveChangesAsync();
        }



        // Update payment status
        public async Task UpdateStatusAsync(
            int paymentId,
            string status)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p =>
                    p.PaymentId == paymentId);


            if (payment != null)
            {
                payment.PaymentStatus = status;

                _context.Payments.Update(payment);

                await _context.SaveChangesAsync();
            }
        }



        // Mark payment completed
        public async Task CompleteAsync(
            int paymentId)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p =>
                    p.PaymentId == paymentId);


            if (payment != null)
            {
                payment.PaymentStatus = "Completed";

                _context.Payments.Update(payment);

                await _context.SaveChangesAsync();
            }
        }



        // Refund payment
        public async Task RefundAsync(
            int paymentId)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p =>
                    p.PaymentId == paymentId);


            if (payment != null)
            {
                payment.PaymentStatus = "Refunded";

                _context.Payments.Update(payment);

                await _context.SaveChangesAsync();
            }
        }



        // Check payment exists
        public async Task<bool> ExistsAsync(
            int paymentId)
        {
            return await _context.Payments
                .AnyAsync(p =>
                    p.PaymentId == paymentId);
        }



        // Check booking already paid
        public async Task<bool>
            IsPaymentCompletedAsync(
                int bookingId)
        {
            return await _context.Payments
                .AnyAsync(p =>
                    p.BookingId == bookingId &&
                    p.PaymentStatus == "Completed");
        }



        // Payment history
        public async Task<IEnumerable<Payment>>
            GetPaymentHistoryAsync(
                int customerId)
        {
            return await _context.Payments
                .Where(p =>
                    p.Booking.CustomerId == customerId)
                .Include(p => p.Booking)
                .ToListAsync();
        }
    }
}