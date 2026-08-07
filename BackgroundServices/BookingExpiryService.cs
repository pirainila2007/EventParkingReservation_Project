using EventParkingReservation.Data;
using EventParkingReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.BackgroundServices
{
    public class BookingExpiryService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BookingExpiryService> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(1);

        public BookingExpiryService(
            IServiceScopeFactory scopeFactory,
            ILogger<BookingExpiryService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ExpirePendingBookingsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while expiring pending bookings.");
                }

                await Task.Delay(_interval, stoppingToken);
            }
        }

        private async Task ExpirePendingBookingsAsync(CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var now = DateTime.Now;

            using var transaction = await db.Database.BeginTransactionAsync(stoppingToken);

            var expiredBookings = await db.Bookings
                .Include(b => b.BookingSeats)
                .ThenInclude(bs => bs.Seat)
                .Include(b => b.ParkingReservation)
                .ThenInclude(pr => pr.ParkingSlot)
                .Where(b => b.Status == "Pending"
                    && b.HoldExpiresAt != null
                    && b.HoldExpiresAt < now)
                .ToListAsync(stoppingToken);

            if (expiredBookings.Count == 0)
            {
                await transaction.CommitAsync(stoppingToken);
                return;
            }

            foreach (var booking in expiredBookings)
            {
                booking.Status = "Expired";

                foreach (var bookingSeat in booking.BookingSeats)
                {
                    if (bookingSeat.Seat != null)
                    {
                        bookingSeat.Seat.Status = "Available";
                    }
                }

                if (booking.ParkingReservation?.ParkingSlot != null)
                {
                    booking.ParkingReservation.ParkingSlot.Status = "Available";
                }

                db.Notifications.Add(new Notification
                {
                    CustomerId = booking.CustomerId,
                    Message = $"Your booking {booking.BookingNumber} has expired because payment was not completed in time. Your seats and parking slot have been released.",
                    Type = "Booking",
                    IsRead = false,
                    CreatedDate = now
                });
            }

            await db.SaveChangesAsync(stoppingToken);
            await transaction.CommitAsync(stoppingToken);

            _logger.LogInformation(
                "Expired {Count} pending booking(s) at {Time}.",
                expiredBookings.Count,
                now);
        }
    }
}
