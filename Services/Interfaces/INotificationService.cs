using EventParkingReservation.DTOs.Notification;

namespace EventParkingReservation.Services.Interfaces
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationResponseDto>>
            GetAllAsync();

        Task<IEnumerable<NotificationResponseDto>>
            GetByCustomerIdAsync(int customerId);

        Task<NotificationResponseDto?>
            GetByIdAsync(int id);

        Task<NotificationResponseDto>
            AddAsync(CreateNotificationDto dto);

        Task MarkAsReadAsync(int id);

        Task DeleteAsync(int id);
    }
}