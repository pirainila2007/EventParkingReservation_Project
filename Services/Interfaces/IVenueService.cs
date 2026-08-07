using EventParkingReservation.Models;

namespace EventParkingReservation.Services.Interfaces
{
    public interface IVenueService
    {
        Task<IEnumerable<Venue>> GetAllAsync();

        Task<Venue?> GetByIdAsync(int id);

        Task AddAsync(Venue venue);

        Task UpdateAsync(Venue venue);

        Task DeleteAsync(int id);

        Task<IEnumerable<Venue>> SearchAsync(string search);

        Task<bool> IsVenueAvailableAsync(
            int venueId,
            DateOnly eventDate);

        Task<IEnumerable<Venue>> GetAvailableVenuesAsync(
            DateOnly eventDate);
    }
}