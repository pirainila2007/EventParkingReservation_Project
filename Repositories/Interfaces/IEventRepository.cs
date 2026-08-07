using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllAsync();

        Task<Event?> GetByIdAsync(int id);

        Task AddAsync(Event eventEntity);

        Task UpdateAsync(Event eventEntity);

        Task DeleteAsync(Event eventEntity);

        Task<IEnumerable<Event>> SearchAsync(string search);

        Task<IEnumerable<Event>> GetByCategoryAsync(int categoryId);

        Task<IEnumerable<Event>> GetByVenueAsync(int venueId);

        Task<IEnumerable<Event>> GetByDateAsync(DateOnly date);

        Task<IEnumerable<Event>> GetUpcomingEventsAsync();

        Task<bool> ExistsAsync(int eventId);

        Task<bool> IsEventAvailableAsync(int venueId, DateOnly eventDate);

        Task<int> CountAsync();
    }
}
