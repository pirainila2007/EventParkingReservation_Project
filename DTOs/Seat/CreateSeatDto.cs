using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.DTOs.Seat
{
    public class CreateSeatDto
    {
        [Required]
        public int EventId { get; set; }

        [Required]
        [StringLength(20)]
        public string SeatNumber { get; set; } = string.Empty;
    }
}