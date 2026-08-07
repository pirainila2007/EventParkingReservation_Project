using EventParkingReservation.Models;

namespace EventParkingReservation.Repositories.Interfaces
{
    public interface INotificationRepository
    {
        Task<IEnumerable<Notification>> GetAllAsync();

        Task<Notification?> GetByIdAsync(int id);

        Task<IEnumerable<Notification>> GetByCustomerAsync(int customerId);

        Task AddAsync(Notification notification);

        Task UpdateAsync(Notification notification);

        Task MarkAsReadAsync(int notificationId);

        Task MarkAllAsReadAsync(int customerId);

        Task DeleteAsync(Notification notification);

        Task<bool> ExistsAsync(int notificationId);

        Task<int> GetUnreadCountAsync(int customerId);

        Task DeleteOldAsync(DateTime date);
    }
}
