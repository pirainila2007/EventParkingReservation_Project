using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.DTOs.Notification
{
    public class CreateNotificationDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(500)]
        public string Message { get; set; }
            = string.Empty;

        [Required]
        [StringLength(50)]
        public string Type { get; set; }
            = string.Empty;
    }
}