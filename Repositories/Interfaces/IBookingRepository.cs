using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface IBookingRepository
    {
        Task<IEnumerable<Booking>> GetAllAsync();

        Task<Booking?> GetByIdAsync(int id);

        Task<IEnumerable<Booking>> GetByCustomerAsync(int customerId);

        Task<IEnumerable<Booking>> GetByEventAsync(int eventId);

        Task AddAsync(Booking booking);

        Task UpdateAsync(Booking booking);

        Task ConfirmAsync(int bookingId);

        Task CancelAsync(int bookingId);

        Task DeleteAsync(Booking booking);

        Task<bool> ExistsAsync(int bookingId);

        Task<bool> HasExistingBookingAsync(int customerId, int eventId);

        Task<IEnumerable<Booking>> GetHistoryAsync(int customerId);

        Task<int> CountAsync();
    }
}
