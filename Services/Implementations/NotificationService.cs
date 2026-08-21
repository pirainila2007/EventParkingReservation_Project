using EventParkingReservation.DTOs.Notification;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class NotificationService
        : INotificationService
    {
        private readonly INotificationRepository
            _repository;

        public NotificationService(
            INotificationRepository repository)
        {
            _repository = repository;
        }

        // GET ALL
        public async Task<IEnumerable<NotificationResponseDto>>
            GetAllAsync()
        {
            var notifications =
                await _repository.GetAllAsync();

            return notifications
                .Select(MapToResponse);
        }

        // GET BY CUSTOMER
        public async Task<IEnumerable<NotificationResponseDto>>
            GetByCustomerIdAsync(int customerId)
        {
            var notifications =
                await _repository
                    .GetByCustomerIdAsync(customerId);

            return notifications
                .Select(MapToResponse);
        }

        // GET BY ID
        public async Task<NotificationResponseDto?>
            GetByIdAsync(int id)
        {
            var notification =
                await _repository.GetByIdAsync(id);

            if (notification == null)
            {
                return null;
            }

            return MapToResponse(notification);
        }

        // CREATE
        public async Task<NotificationResponseDto>
            AddAsync(CreateNotificationDto dto)
        {
            bool customerExists =
                await _repository
                    .CustomerExistsAsync(
                        dto.CustomerId);

            if (!customerExists)
            {
                throw new InvalidOperationException(
                    "Customer not found");
            }

            var notification =
                new Notification
                {
                    CustomerId =
                        dto.CustomerId,

                    Message =
                        dto.Message.Trim(),

                    Type =
                        dto.Type.Trim(),

                    IsRead = false,

                    CreatedDate =
                        DateTime.UtcNow
                };

            await _repository
                .AddAsync(notification);

            return MapToResponse(notification);
        }

        // MARK AS READ
        public async Task MarkAsReadAsync(int id)
        {
            var notification =
                await _repository.GetByIdAsync(id);

            if (notification == null)
            {
                throw new KeyNotFoundException(
                    "Notification not found");
            }

            notification.IsRead = true;

            await _repository
                .UpdateAsync(notification);
        }

        // DELETE
        public async Task DeleteAsync(int id)
        {
            var notification =
                await _repository.GetByIdAsync(id);

            if (notification == null)
            {
                throw new KeyNotFoundException(
                    "Notification not found");
            }

            await _repository
                .DeleteAsync(notification);
        }

        private static NotificationResponseDto
            MapToResponse(
                Notification notification)
        {
            return new NotificationResponseDto
            {
                NotificationId =
                    notification.NotificationId,

                CustomerId =
                    notification.CustomerId,

                Message =
                    notification.Message,

                Type =
                    notification.Type,

                IsRead =
                    notification.IsRead,

                CreatedDate =
                    notification.CreatedDate
            };
        }
    }
}