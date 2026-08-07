using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class NotificationService
        : INotificationService
    {
        private readonly INotificationRepository _repository;
        private readonly ICustomerRepository _customerRepository;



        public NotificationService(
            INotificationRepository repository,
            ICustomerRepository customerRepository)
        {
            _repository = repository;
            _customerRepository = customerRepository;
        }



        // Get all notifications
        public async Task<IEnumerable<Notification>>
            GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }



        // Get notification details
        public async Task<Notification?>
            GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }



        // Customer notifications
        public async Task<IEnumerable<Notification>>
            GetByCustomerAsync(
                int customerId)
        {

            bool customerExists =
                await _customerRepository
                .ExistsAsync(customerId);


            if (!customerExists)
            {
                throw new Exception(
                    "Customer not found");
            }


            return await _repository
                .GetByCustomerAsync(customerId);
        }



        // Create notification
        public async Task AddAsync(
            Notification notification)
        {

            bool customerExists =
                await _customerRepository
                .ExistsAsync(
                    notification.CustomerId);


            if (!customerExists)
            {
                throw new Exception(
                    "Customer not found");
            }



            notification.IsRead = false;

            notification.CreatedDate =
                DateTime.Now;


            await _repository
                .AddAsync(notification);
        }



        // Update notification
        public async Task UpdateAsync(
            Notification notification)
        {
            await _repository
                .UpdateAsync(notification);
        }



        // Mark single notification read
        public async Task MarkAsReadAsync(
            int notificationId)
        {

            bool exists =
                await _repository
                .ExistsAsync(notificationId);


            if (!exists)
            {
                throw new Exception(
                    "Notification not found");
            }


            await _repository
                .MarkAsReadAsync(
                    notificationId);
        }



        // Mark all notifications read
        public async Task MarkAllAsReadAsync(
            int customerId)
        {

            bool customerExists =
                await _customerRepository
                .ExistsAsync(customerId);


            if (!customerExists)
            {
                throw new Exception(
                    "Customer not found");
            }


            await _repository
                .MarkAllAsReadAsync(
                    customerId);
        }



        // Delete notification
        public async Task DeleteAsync(
            int id)
        {
            var notification =
                await _repository
                .GetByIdAsync(id);


            if (notification == null)
            {
                throw new Exception(
                    "Notification not found");
            }


            await _repository
                .DeleteAsync(notification);
        }



        // Unread count
        public async Task<int>
            GetUnreadCountAsync(
                int customerId)
        {
            return await _repository
                .GetUnreadCountAsync(
                    customerId);
        }
    }
}