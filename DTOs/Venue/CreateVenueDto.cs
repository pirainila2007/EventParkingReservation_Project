using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.DTOs.Venue
{
    public class CreateVenueDto
    {
        [Required]
        [StringLength(150)]
        public string VenueName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Range(1, 100000)]
        public int Capacity { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
    }
}