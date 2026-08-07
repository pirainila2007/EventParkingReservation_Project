namespace EventParkingReservation.DTOs.BookingSeat
{
    public class BookingSeatResponseDto
    {
        public int BookingSeatId { get; set; }

        public int BookingId { get; set; }

        public string BookingNumber { get; set; } = string.Empty;

        public int SeatId { get; set; }

        public string SeatNumber { get; set; } = string.Empty;

        public string SeatType { get; set; } = string.Empty;

        public decimal SeatPrice { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}