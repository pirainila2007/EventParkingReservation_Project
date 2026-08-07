using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<EventCategory>> GetAllAsync();

        Task<EventCategory?> GetByIdAsync(int id);

        Task AddAsync(EventCategory category);

        Task UpdateAsync(EventCategory category);

        Task DeleteAsync(EventCategory category);

        Task<IEnumerable<EventCategory>> SearchAsync(string search);

        Task<bool> ExistsAsync(int id);

        Task<bool> CategoryExistsAsync(string categoryName);

        Task<IEnumerable<Event>> GetEventsByCategoryAsync(int categoryId);

        Task ActivateAsync(EventCategory category);

        Task DeactivateAsync(EventCategory category);
    }
}
