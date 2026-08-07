using EventParkingReservation.Models;

namespace EventParkingReservation.Services.Interfaces
{
    public interface IParkingSlotService
    {
        Task<IEnumerable<ParkingSlot>> GetAllAsync();

        Task<ParkingSlot?> GetByIdAsync(int id);

        Task<IEnumerable<ParkingSlot>> GetByEventAsync(
            int eventId);

        Task<IEnumerable<ParkingSlot>> GetAvailableSlotsAsync(
            int eventId);

        Task AddAsync(ParkingSlot slot);

        Task AddRangeAsync(
            IEnumerable<ParkingSlot> slots);

        Task UpdateAsync(ParkingSlot slot);

        Task ReserveAsync(int parkingSlotId);

        Task ReleaseAsync(int parkingSlotId);

        Task DeleteAsync(int id);

        Task<bool> IsAvailableAsync(
            int parkingSlotId);

        Task<int> CountAvailableSlotsAsync(
            int eventId);
    }
}
