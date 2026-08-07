using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.Models
{
    public class EventCategory
    {
        [Key]
        public int CategoryId { get; set; }


        [Required]
        public string CategoryName { get; set; }


        public string Description { get; set; }


        public string Status { get; set; }
            = "Active";



        // Navigation

        public ICollection<Event> Events { get; set; }
            = new List<Event>();
    }
}