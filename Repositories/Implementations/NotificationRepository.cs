using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ApplicationDbContext _context;


        public NotificationRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }



        // Get all notifications
        public async Task<IEnumerable<Notification>> GetAllAsync()
        {
            return await _context.Notifications
                .Include(n => n.Customer)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }



        // Get notification by id
        public async Task<Notification?> GetByIdAsync(int id)
        {
            return await _context.Notifications
                .Include(n => n.Customer)
                .FirstOrDefaultAsync(n =>
                    n.NotificationId == id);
        }



        // Get customer notifications
        public async Task<IEnumerable<Notification>>
            GetByCustomerAsync(int customerId)
        {
            return await _context.Notifications
                .Where(n =>
                    n.CustomerId == customerId)
                .OrderByDescending(n =>
                    n.CreatedDate)
                .ToListAsync();
        }



        // Create notification
        public async Task AddAsync(
            Notification notification)
        {
            await _context.Notifications
                .AddAsync(notification);

            await _context.SaveChangesAsync();
        }



        // Update notification
        public async Task UpdateAsync(
            Notification notification)
        {
            _context.Notifications
                .Update(notification);

            await _context.SaveChangesAsync();
        }



        // Mark notification as read
        public async Task MarkAsReadAsync(
            int notificationId)
        {
            var notification =
                await _context.Notifications
                .FirstOrDefaultAsync(n =>
                    n.NotificationId == notificationId);


            if (notification != null)
            {
                notification.IsRead = true;

                _context.Notifications
                    .Update(notification);

                await _context.SaveChangesAsync();
            }
        }



        // Mark all customer notifications as read
        public async Task MarkAllAsReadAsync(
            int customerId)
        {
            var notifications =
                await _context.Notifications
                .Where(n =>
                    n.CustomerId == customerId &&
                    !n.IsRead)
                .ToListAsync();


            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }


            await _context.SaveChangesAsync();
        }



        // Delete notification
        public async Task DeleteAsync(
            Notification notification)
        {
            _context.Notifications
                .Remove(notification);

            await _context.SaveChangesAsync();
        }



        // Check notification exists
        public async Task<bool> ExistsAsync(
            int notificationId)
        {
            return await _context.Notifications
                .AnyAsync(n =>
                    n.NotificationId == notificationId);
        }



        // Count unread notifications
        public async Task<int>
            GetUnreadCountAsync(
                int customerId)
        {
            return await _context.Notifications
                .CountAsync(n =>
                    n.CustomerId == customerId &&
                    !n.IsRead);
        }



        // Delete old notifications
        public async Task DeleteOldAsync(
            DateTime date)
        {
            var notifications =
                await _context.Notifications
                .Where(n =>
                    n.CreatedDate < date)
                .ToListAsync();


            _context.Notifications
                .RemoveRange(notifications);

            await _context.SaveChangesAsync();
        }
    }
}