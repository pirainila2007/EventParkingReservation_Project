using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class VenueService : IVenueService
    {
        private readonly IVenueRepository _repository;


        public VenueService(
            IVenueRepository repository)
        {
            _repository = repository;
        }



        // Get all venues
        public async Task<IEnumerable<Venue>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }



        // Get venue details
        public async Task<Venue?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }



        // Add venue
        public async Task AddAsync(Venue venue)
        {
            await _repository.AddAsync(venue);
        }



        // Update venue
        public async Task UpdateAsync(
            Venue venue)
        {
            await _repository.UpdateAsync(venue);
        }



        // Delete venue
        public async Task DeleteAsync(int id)
        {
            var venue =
                await _repository.GetByIdAsync(id);


            if (venue == null)
            {
                throw new Exception(
                    "Venue not found");
            }


            await _repository.DeleteAsync(venue);
        }



        // Search venue
        public async Task<IEnumerable<Venue>>
            SearchAsync(string search)
        {
            return await _repository.SearchAsync(search);
        }



        // Check availability
        public async Task<bool>
            IsVenueAvailableAsync(
                int venueId,
                DateOnly eventDate)
        {
            return await _repository
                .IsVenueAvailableAsync(
                    venueId,
                    eventDate);
        }



        // Get available venues
        public async Task<IEnumerable<Venue>>
            GetAvailableVenuesAsync(
                DateOnly eventDate)
        {
            return await _repository
                .GetAvailableVenuesAsync(eventDate);
        }
    }
}