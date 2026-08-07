namespace EventParkingReservation.DTOs.Seat
{
    public class SeatDto
    {
        public int SeatId { get; set; }

        public int EventId { get; set; }

        public string SeatNumber { get; set; } = string.Empty;

        public bool IsBooked { get; set; }
    }
}