using EventParkingReservation.Models;

namespace EventParkingReservation.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllAsync();

        Task<Customer?> GetByIdAsync(int id);

        Task<Customer?> GetByEmailAsync(string email);

        Task AddAsync(Customer customer);

        Task UpdateAsync(Customer customer);

        Task DeleteAsync(int id);

        Task ReactivateAsync(int id);

        Task<IEnumerable<Customer>> SearchAsync(string search);
    }
}