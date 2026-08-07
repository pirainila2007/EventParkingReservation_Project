using EventParkingReservation.Models;

namespace EventParkingReservation.Services.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<Notification>> GetAllAsync();

        Task<Notification?> GetByIdAsync(
            int id);

        Task<IEnumerable<Notification>>
            GetByCustomerAsync(
                int customerId);

        Task AddAsync(
            Notification notification);

        Task UpdateAsync(
            Notification notification);

        Task MarkAsReadAsync(
            int notificationId);

        Task MarkAllAsReadAsync(
            int customerId);

        Task DeleteAsync(
            int id);

        Task<int> GetUnreadCountAsync(
            int customerId);
    }
}