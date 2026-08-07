using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.DTOs.Parking
{
    public class UpdateParkingSlotDto
    {
        [Required]
        [StringLength(20)]
        public string SlotNumber { get; set; } = string.Empty;

        [Required]
        public bool IsReserved { get; set; }
    }
}