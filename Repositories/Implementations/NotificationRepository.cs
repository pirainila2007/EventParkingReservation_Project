using EventParkingReservation.Data;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Repositories.Implementations
{
    public class NotificationRepository
        : INotificationRepository
    {
        private readonly ApplicationDbContext _context;

        public NotificationRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<IEnumerable<Notification>>
            GetAllAsync()
        {
            return await _context.Notifications
                .AsNoTracking()
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }

        // GET BY CUSTOMER
        public async Task<IEnumerable<Notification>>
            GetByCustomerIdAsync(int customerId)
        {
            return await _context.Notifications
                .AsNoTracking()
                .Where(n =>
                    n.CustomerId == customerId)
                .OrderByDescending(
                    n => n.CreatedDate)
                .ToListAsync();
        }

        // GET BY ID
        public async Task<Notification?>
            GetByIdAsync(int id)
        {
            return await _context.Notifications
                .FirstOrDefaultAsync(
                    n => n.NotificationId == id);
        }

        // CHECK CUSTOMER EXISTS
        public async Task<bool>
            CustomerExistsAsync(int customerId)
        {
            return await _context.Customers
                .AnyAsync(
                    c => c.CustomerId == customerId);
        }

        // ADD
        public async Task AddAsync(
            Notification notification)
        {
            await _context.Notifications
                .AddAsync(notification);

            await _context.SaveChangesAsync();
        }

        // UPDATE
        public async Task UpdateAsync(
            Notification notification)
        {
            _context.Notifications
                .Update(notification);

            await _context.SaveChangesAsync();
        }

        // DELETE
        public async Task DeleteAsync(
            Notification notification)
        {
            _context.Notifications
                .Remove(notification);

            await _context.SaveChangesAsync();
        }
    }
}