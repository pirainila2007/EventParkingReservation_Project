using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.DTOs.Customer
{
    public class UpdateCustomerDto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(15)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Active";
    }
}