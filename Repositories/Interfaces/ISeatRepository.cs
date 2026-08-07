using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface ISeatRepository
    {
        Task<IEnumerable<Seat>> GetAllAsync();

        Task<Seat?> GetByIdAsync(int id);

        Task<IEnumerable<Seat>> GetByEventAsync(int eventId);

        Task<IEnumerable<Seat>> GetAvailableSeatsAsync(int eventId);

        Task AddAsync(Seat seat);

        Task AddRangeAsync(IEnumerable<Seat> seats);

        Task UpdateAsync(Seat seat);

        Task UpdateStatusAsync(int seatId, string status);

        Task DeleteAsync(Seat seat);

        Task<bool> ExistsAsync(int seatId);

        Task<bool> IsSeatAvailableAsync(int seatId);

        Task<int> CountAvailableSeatsAsync(int eventId);
    }
}
