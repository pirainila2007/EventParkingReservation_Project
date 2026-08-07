using EventParkingReservation.Models;

namespace EventParkingReservation.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<Payment>> GetAllAsync();

        Task<Payment?> GetByIdAsync(
            int id);

        Task<Payment?> GetByBookingIdAsync(
            int bookingId);

        Task AddAsync(
            Payment payment);

        Task UpdateAsync(
            Payment payment);

        Task UpdateStatusAsync(
            int paymentId,
            string status);

        Task CompleteAsync(
            int paymentId);

        Task RefundAsync(
            int paymentId);

        Task<bool> IsPaymentCompletedAsync(
            int bookingId);

        Task<IEnumerable<Payment>>
            GetPaymentHistoryAsync(
            int customerId);
    }
}