using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task<IEnumerable<Payment>> GetAllAsync();

        Task<Payment?> GetByIdAsync(int id);

        Task<Payment?> GetByBookingIdAsync(
            int bookingId);

        Task<Booking?> GetBookingByIdAsync(
            int bookingId);

        Task AddAsync(Payment payment);
    }
}