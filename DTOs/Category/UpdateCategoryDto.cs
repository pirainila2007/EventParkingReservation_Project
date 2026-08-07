using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.DTOs.Category
{
    public class UpdateCategoryDto
    {
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;
    }
}