using EventParkingReservation.Models;

namespace EventParkingReservation.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<EventCategory>> GetAllAsync();

        Task<EventCategory?> GetByIdAsync(int id);

        Task AddAsync(EventCategory category);

        Task UpdateAsync(EventCategory category);

        Task DeleteAsync(int id);

        Task<IEnumerable<EventCategory>> SearchAsync(
            string search);

        Task ActivateAsync(int id);

        Task DeactivateAsync(int id);

        Task<IEnumerable<Event>> GetEventsByCategoryAsync(
            int categoryId);
    }
}