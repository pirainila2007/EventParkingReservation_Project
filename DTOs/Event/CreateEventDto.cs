using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.DTOs.Event
{
    public class CreateEventDto
    {
        [Required]
        [StringLength(150)]
        public string EventName { get; set; } = string.Empty;

        [Required]
        public DateOnly EventDate { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 100000)]
        public decimal TicketPrice { get; set; }

        [Required]
        [Range(0, 100000)]
        public decimal ParkingFee { get; set; }

        [Required]
        [Range(1, 100000)]
        public int Capacity { get; set; }

        [Required]
        public int VenueId { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}