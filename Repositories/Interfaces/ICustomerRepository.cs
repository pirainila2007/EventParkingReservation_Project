using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllAsync();

        Task<Customer?> GetByIdAsync(int id);

        Task<Customer?> GetByEmailAsync(string email);

        Task AddAsync(Customer customer);

        Task UpdateAsync(Customer customer);

        Task DeleteAsync(Customer customer);

        Task ReactivateAsync(Customer customer);

        Task<bool> EmailExistsAsync(string email);

        Task<IEnumerable<Customer>> SearchAsync(string search);

        Task<bool> ExistsAsync(int id);
    }
}
