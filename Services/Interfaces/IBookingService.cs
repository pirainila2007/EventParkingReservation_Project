using EventParkingReservation.DTOs.Booking;
using EventParkingReservation.Models;

namespace EventParkingReservation.Services.Interfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<Booking>> GetAllAsync();

        Task<Booking?> GetByIdAsync(int id);

        Task<IEnumerable<Booking>> GetByCustomerAsync(int customerId);

        Task<IEnumerable<Booking>> GetByEventAsync(int eventId);


        // NEW METHOD
        Task<Booking> CreateBookingAsync(CreateBookingDto dto);


        Task UpdateAsync(Booking booking);

        Task ConfirmAsync(int id);

        Task CancelAsync(int id);

        Task<IEnumerable<Booking>> GetHistoryAsync(int customerId);

        Task DeleteAsync(int id);
    }
}