namespace EventParkingReservation.DTOs.Booking
{
    public class UpdateBookingDto
    {
        public int BookingId { get; set; }

        public string Status { get; set; } = string.Empty;

        public string PaymentStatus { get; set; } = string.Empty;
    }
}