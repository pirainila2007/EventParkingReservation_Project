using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IVenueRepository _venueRepository;
        private readonly ICategoryRepository _categoryRepository;



        public EventService(
            IEventRepository eventRepository,
            IVenueRepository venueRepository,
            ICategoryRepository categoryRepository)
        {
            _eventRepository = eventRepository;
            _venueRepository = venueRepository;
            _categoryRepository = categoryRepository;
        }



        // Get all events
        public async Task<IEnumerable<Event>> GetAllAsync()
        {
            return await _eventRepository.GetAllAsync();
        }



        // Get event details
        public async Task<Event?> GetByIdAsync(int id)
        {
            return await _eventRepository.GetByIdAsync(id);
        }



        // Create event
        public async Task AddAsync(
            Event eventEntity)
        {

            // Check category exists
            bool categoryExists =
                await _categoryRepository
                .ExistsAsync(eventEntity.CategoryId);


            if (!categoryExists)
            {
                throw new Exception(
                    "Category not found");
            }



            // Check venue exists
            bool venueExists =
                await _venueRepository
                .ExistsAsync(eventEntity.VenueId);


            if (!venueExists)
            {
                throw new Exception(
                    "Venue not found");
            }



            // Check venue availability
            bool available =
                await _venueRepository
                .IsVenueAvailableAsync(
                    eventEntity.VenueId,
                    eventEntity.EventDate);



            if (!available)
            {
                throw new Exception(
                    "Venue already booked");
            }



            eventEntity.Status = "Active";


            await _eventRepository
                .AddAsync(eventEntity);
        }



        // Update event
        public async Task UpdateAsync(
            Event eventEntity)
        {
            await _eventRepository
                .UpdateAsync(eventEntity);
        }



        // Delete event
        public async Task DeleteAsync(
            int id)
        {
            var eventEntity =
                await _eventRepository
                .GetByIdAsync(id);



            if (eventEntity == null)
            {
                throw new Exception(
                    "Event not found");
            }



            await _eventRepository
                .DeleteAsync(eventEntity);
        }



        // Search events
        public async Task<IEnumerable<Event>>
            SearchAsync(string search)
        {
            return await _eventRepository
                .SearchAsync(search);
        }



        // Category filter
        public async Task<IEnumerable<Event>>
            GetByCategoryAsync(
                int categoryId)
        {
            return await _eventRepository
                .GetByCategoryAsync(categoryId);
        }



        // Venue filter
        public async Task<IEnumerable<Event>>
            GetByVenueAsync(
                int venueId)
        {
            return await _eventRepository
                .GetByVenueAsync(venueId);
        }



        // Date filter
        public async Task<IEnumerable<Event>>
            GetByDateAsync(
                DateOnly date)
        {
            return await _eventRepository
                .GetByDateAsync(date);
        }



        // Upcoming events
        public async Task<IEnumerable<Event>>
            GetUpcomingEventsAsync()
        {
            return await _eventRepository
                .GetUpcomingEventsAsync();
        }
    }
}