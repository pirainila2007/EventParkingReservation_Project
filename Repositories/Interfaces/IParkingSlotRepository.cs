using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface IParkingSlotRepository
    {
        Task<IEnumerable<ParkingSlot>> GetAllAsync();

        Task<IEnumerable<ParkingSlot>> GetByEventIdAsync(int eventId);

        Task<ParkingSlot?> GetByIdAsync(int id);

        Task<bool> EventExistsAsync(int eventId);

        Task<bool> SlotNumberExistsAsync(
            int eventId,
            string slotNumber,
            int? excludeId = null);

        Task<bool> HasReservationAsync(int parkingSlotId);

        Task AddAsync(ParkingSlot parkingSlot);

        Task UpdateAsync(ParkingSlot parkingSlot);

        Task DeleteAsync(ParkingSlot parkingSlot);
    }
}