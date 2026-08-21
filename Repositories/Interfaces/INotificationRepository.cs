using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        Task<IEnumerable<Notification>>
            GetAllAsync();

        Task<IEnumerable<Notification>>
            GetByCustomerIdAsync(int customerId);

        Task<Notification?>
            GetByIdAsync(int id);

        Task<bool>
            CustomerExistsAsync(int customerId);

        Task AddAsync(Notification notification);

        Task UpdateAsync(Notification notification);

        Task DeleteAsync(Notification notification);
    }
}