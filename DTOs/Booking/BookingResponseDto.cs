namespace EventParkingReservation.DTOs.Booking
{
    public class BookingResponseDto
    {
        public int BookingId { get; set; }

        public string BookingNumber { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string EventName { get; set; } = string.Empty;

        public DateTime BookingDate { get; set; }

        public int TotalSeats { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = string.Empty;

        public string PaymentStatus { get; set; } = string.Empty;
    }
}