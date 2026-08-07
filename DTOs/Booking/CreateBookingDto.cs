namespace EventParkingReservation.DTOs.Booking
{
    public class CreateBookingDto
    {
        public int CustomerId { get; set; }

        public int EventId { get; set; }

        public int TotalSeats { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Pending";
    }
}