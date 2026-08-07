using EventParkingReservation.Models;

namespace EventParkingReservation.Services.Interfaces
{
    public interface ISeatService
    {
        Task<IEnumerable<Seat>> GetAllAsync();

        Task<Seat?> GetByIdAsync(int id);

        Task<IEnumerable<Seat>> GetByEventAsync(
            int eventId);

        Task<IEnumerable<Seat>> GetAvailableSeatsAsync(
            int eventId);

        Task AddAsync(Seat seat);

        Task AddRangeAsync(
            IEnumerable<Seat> seats);

        Task UpdateAsync(Seat seat);

        Task UpdateStatusAsync(
            int seatId,
            string status);

        Task DeleteAsync(int id);

        Task<bool> IsSeatAvailableAsync(
            int seatId);

        Task<int> CountAvailableSeatsAsync(
            int eventId);
    }
}