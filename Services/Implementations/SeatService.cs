using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class SeatService : ISeatService
    {
        private readonly ISeatRepository _repository;
        private readonly IEventRepository _eventRepository;


        public SeatService(
            ISeatRepository repository,
            IEventRepository eventRepository)
        {
            _repository = repository;
            _eventRepository = eventRepository;
        }



        // Get all seats
        public async Task<IEnumerable<Seat>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }



        // Get seat details
        public async Task<Seat?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }



        // Get event seats
        public async Task<IEnumerable<Seat>>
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



        // Available seats
        public async Task<IEnumerable<Seat>>
            GetAvailableSeatsAsync(
                int eventId)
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
                .GetAvailableSeatsAsync(eventId);
        }



        // Add single seat
        public async Task AddAsync(
            Seat seat)
        {
            await _repository
                .AddAsync(seat);
        }



        // Add multiple seats
        public async Task AddRangeAsync(
            IEnumerable<Seat> seats)
        {
            await _repository
                .AddRangeAsync(seats);
        }



        // Update seat
        public async Task UpdateAsync(
            Seat seat)
        {
            await _repository
                .UpdateAsync(seat);
        }



        // Update seat status
        public async Task UpdateStatusAsync(
            int seatId,
            string status)
        {

            bool exists =
                await _repository
                .ExistsAsync(seatId);


            if (!exists)
            {
                throw new Exception(
                    "Seat not found");
            }


            await _repository
                .UpdateStatusAsync(
                    seatId,
                    status);
        }



        // Delete seat
        public async Task DeleteAsync(
            int id)
        {
            var seat =
                await _repository
                .GetByIdAsync(id);



            if (seat == null)
            {
                throw new Exception(
                    "Seat not found");
            }



            await _repository
                .DeleteAsync(seat);
        }



        // Check availability
        public async Task<bool>
            IsSeatAvailableAsync(
                int seatId)
        {
            return await _repository
                .IsSeatAvailableAsync(seatId);
        }



        // Count available seats
        public async Task<int>
            CountAvailableSeatsAsync(
                int eventId)
        {
            return await _repository
                .CountAvailableSeatsAsync(eventId);
        }
    }
}