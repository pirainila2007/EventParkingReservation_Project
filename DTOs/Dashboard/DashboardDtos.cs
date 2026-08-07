namespace EventParkingReservation.DTOs.Dashboard
{
    // BRD Section 5.2 — Administrator Dashboard
    public class AdminDashboardDto
    {
        public int TotalEvents { get; set; }
        public int TotalBookings { get; set; }
        public int AvailableSeats { get; set; }
        public int OccupiedParkingSlots { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalCustomers { get; set; }
    }

    // BRD Section 5.1 — Customer Dashboard
    public class CustomerDashboardDto
    {
        public List<UpcomingBookingDto> UpcomingBookings { get; set; } = new();
        public List<ReservedParkingDto> ReservedParking { get; set; } = new();
        public List<RecentPaymentDto> RecentPayments { get; set; } = new();
        public int UnreadNotificationCount { get; set; }
    }

    public class UpcomingBookingDto
    {
        public int BookingId { get; set; }
        public string BookingNumber { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;
        public DateOnly EventDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
    }

    public class ReservedParkingDto
    {
        public int BookingId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string SlotNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class RecentPaymentDto
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; }
    }
}
