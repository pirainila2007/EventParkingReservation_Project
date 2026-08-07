using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.DTOs.Venue
{
    public class UpdateVenueDto
    {
        [Required]
        [StringLength(100)]
        public string VenueName { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Range(1, 100000)]
        public int Capacity { get; set; }
    }
}