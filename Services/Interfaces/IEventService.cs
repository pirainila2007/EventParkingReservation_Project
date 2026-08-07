using EventParkingReservation.Models;

namespace EventParkingReservation.Services.Interfaces
{
    public interface IEventService
    {
        Task<IEnumerable<Event>> GetAllAsync();

        Task<Event?> GetByIdAsync(int id);

        Task AddAsync(Event eventEntity);

        Task UpdateAsync(Event eventEntity);

        Task DeleteAsync(int id);

        Task<IEnumerable<Event>> SearchAsync(
            string search);

        Task<IEnumerable<Event>> GetByCategoryAsync(
            int categoryId);

        Task<IEnumerable<Event>> GetByVenueAsync(
            int venueId);

        Task<IEnumerable<Event>> GetByDateAsync(
            DateOnly date);

        Task<IEnumerable<Event>> GetUpcomingEventsAsync();
    }
}