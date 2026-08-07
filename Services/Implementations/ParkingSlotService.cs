using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class ParkingSlotService : IParkingSlotService
    {
        private readonly IParkingSlotRepository _repository;
        private readonly IEventRepository _eventRepository;


        public ParkingSlotService(
            IParkingSlotRepository repository,
            IEventRepository eventRepository)
        {
            _repository = repository;
            _eventRepository = eventRepository;
        }



        // Get all parking slots
        public async Task<IEnumerable<ParkingSlot>>
            GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }



        // Get slot details
        public async Task<ParkingSlot?>
            GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }



        // Get slots by event
        public async Task<IEnumerable<ParkingSlot>>
            GetByEventAsync(int eventId)
        {

            bool eventExists =
                await _eventRepository
                .ExistsAsync(eventId);


            if (!eventExists)
            {
                throw new Exception(
                    "Event not found");
            }


            return await _repository
                .GetByEventAsync(eventId);
        }



        // Available slots
        public async Task<IEnumerable<ParkingSlot>>
            GetAvailableSlotsAsync(int eventId)
        {

            bool eventExists =
                await _eventRepository
                .ExistsAsync(eventId);


            if (!eventExists)
            {
                throw new Exception(
                    "Event not found");
            }


            return await _repository
                .GetAvailableSlotsAsync(eventId);
        }



        // Add parking slot
        public async Task AddAsync(
            ParkingSlot slot)
        {
            await _repository.AddAsync(slot);
        }



        // Add multiple slots
        public async Task AddRangeAsync(
            IEnumerable<ParkingSlot> slots)
        {
            await _repository.AddRangeAsync(slots);
        }



        // Update slot
        public async Task UpdateAsync(
            ParkingSlot slot)
        {
            await _repository.UpdateAsync(slot);
        }



        // Reserve parking slot
        public async Task ReserveAsync(
            int parkingSlotId)
        {

            bool available =
                await _repository
                .IsAvailableAsync(parkingSlotId);


            if (!available)
            {
                throw new Exception(
                    "Parking slot not available");
            }


            await _repository
                .ReserveAsync(parkingSlotId);
        }



        // Release parking slot
        public async Task ReleaseAsync(
            int parkingSlotId)
        {

            bool exists =
                await _repository
                .ExistsAsync(parkingSlotId);


            if (!exists)
            {
                throw new Exception(
                    "Parking slot not found");
            }


            await _repository
                .ReleaseAsync(parkingSlotId);
        }



        // Delete parking slot
        public async Task DeleteAsync(
            int id)
        {
            var slot =
                await _repository.GetByIdAsync(id);


            if (slot == null)
            {
                throw new Exception(
                    "Parking slot not found");
            }


            await _repository.DeleteAsync(slot);
        }



        // Check availability
        public async Task<bool>
            IsAvailableAsync(
                int parkingSlotId)
        {
            return await _repository
                .IsAvailableAsync(parkingSlotId);
        }



        // Count available slots
        public async Task<int>
            CountAvailableSlotsAsync(
                int eventId)
        {
            return await _repository
                .CountAvailableSlotsAsync(eventId);
        }
    }
}
