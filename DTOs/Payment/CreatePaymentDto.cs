using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.DTOs.Payment
{
    public class CreatePaymentDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int BookingId { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }
            = string.Empty;
    }
}