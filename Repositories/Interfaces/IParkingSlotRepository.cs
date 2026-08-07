using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface IParkingSlotRepository
    {
        Task<IEnumerable<ParkingSlot>> GetAllAsync();

        Task<ParkingSlot?> GetByIdAsync(int id);

        Task<IEnumerable<ParkingSlot>> GetByEventAsync(int eventId);

        Task<IEnumerable<ParkingSlot>> GetAvailableSlotsAsync(int eventId);

        Task AddAsync(ParkingSlot slot);

        Task AddRangeAsync(IEnumerable<ParkingSlot> slots);

        Task UpdateAsync(ParkingSlot slot);

        Task ReserveAsync(int parkingSlotId);

        Task ReleaseAsync(int parkingSlotId);

        Task DeleteAsync(ParkingSlot slot);

        Task<bool> ExistsAsync(int parkingSlotId);

        Task<bool> IsAvailableAsync(int parkingSlotId);

        Task<int> CountAvailableSlotsAsync(int eventId);
    }
}
