using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.Models
{
    public class Venue
    {
        [Key]
        public int VenueId { get; set; }


        [Required]
        public string VenueName { get; set; }


        public string Location { get; set; }


        public int Capacity { get; set; }


        public string Description { get; set; }


        public string Status { get; set; }
            = "Active";



        // Navigation

        public ICollection<Event> Events { get; set; }
            = new List<Event>();
    }
}
