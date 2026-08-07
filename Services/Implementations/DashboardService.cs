using EventParkingReservation.Data;
using EventParkingReservation.DTOs.Dashboard;
using EventParkingReservation.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Services.Implementations
{
    // BRD Section 5 — Dashboards. Aggregates data that already exists in
    // the other tables (built last, per Section 11 Build Order).
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _db;

        public DashboardService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<AdminDashboardDto> GetAdminDashboardAsync()
        {
            var totalEvents = await _db.Events.CountAsync();

            var totalBookings = await _db.Bookings.CountAsync();

            var availableSeats = await _db.Seats
                .CountAsync(s => s.Status == "Available");

            var occupiedParkingSlots = await _db.ParkingSlots
                .CountAsync(p => p.Status != "Available");

            var totalRevenue = await _db.Payments
                .Where(p => p.PaymentStatus == "Completed")
                .SumAsync(p => (decimal?)p.Amount) ?? 0m;

            var totalCustomers = await _db.Customers.CountAsync();

            return new AdminDashboardDto
            {
                TotalEvents = totalEvents,
                TotalBookings = totalBookings,
                AvailableSeats = availableSeats,
                OccupiedParkingSlots = occupiedParkingSlots,
                TotalRevenue = totalRevenue,
                TotalCustomers = totalCustomers
            };
        }

        public async Task<CustomerDashboardDto> GetCustomerDashboardAsync(int customerId)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            var upcomingBookings = await _db.Bookings
                .Include(b => b.Event)
                .Where(b => b.CustomerId == customerId
                    && (b.Status == "Pending" || b.Status == "Confirmed")
                    && b.Event.EventDate >= today)
                .OrderBy(b => b.Event.EventDate)
                .Select(b => new UpcomingBookingDto
                {
                    BookingId = b.BookingId,
                    BookingNumber = b.BookingNumber,
                    EventName = b.Event.EventName,
                    EventDate = b.Event.EventDate,
                    Status = b.Status,
                    TotalAmount = b.TotalAmount
                })
                .ToListAsync();

            var reservedParking = await _db.ParkingReservations
                .Include(pr => pr.Booking)
                .ThenInclude(b => b.Event)
                .Include(pr => pr.ParkingSlot)
                .Where(pr => pr.Booking.CustomerId == customerId
                    && pr.Status == "Reserved")
                .Select(pr => new ReservedParkingDto
                {
                    BookingId = pr.BookingId,
                    EventName = pr.Booking.Event.EventName,
                    SlotNumber = pr.ParkingSlot.SlotNumber,
                    Status = pr.Status
                })
                .ToListAsync();

            var recentPayments = await _db.Payments
                .Include(p => p.Booking)
                .Where(p => p.Booking.CustomerId == customerId)
                .OrderByDescending(p => p.PaymentDate)
                .Take(5)
                .Select(p => new RecentPaymentDto
                {
                    PaymentId = p.PaymentId,
                    BookingId = p.BookingId,
                    Amount = p.Amount,
                    PaymentStatus = p.PaymentStatus,
                    PaymentDate = p.PaymentDate
                })
                .ToListAsync();

            var unreadCount = await _db.Notifications
                .CountAsync(n => n.CustomerId == customerId && !n.IsRead);

            return new CustomerDashboardDto
            {
                UpcomingBookings = upcomingBookings,
                ReservedParking = reservedParking,
                RecentPayments = recentPayments,
                UnreadNotificationCount = unreadCount
            };
        }
    }
}
