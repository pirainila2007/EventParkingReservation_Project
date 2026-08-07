using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface IVenueRepository
    {
        Task<IEnumerable<Venue>> GetAllAsync();

        Task<Venue?> GetByIdAsync(int id);

        Task AddAsync(Venue venue);

        Task UpdateAsync(Venue venue);

        Task DeleteAsync(Venue venue);

        Task<IEnumerable<Venue>> SearchAsync(string search);

        Task<bool> IsVenueAvailableAsync(int venueId, DateOnly eventDate);

        Task<IEnumerable<Venue>> GetAvailableVenuesAsync(DateOnly eventDate);

        Task<bool> ExistsAsync(int id);
    }
}
