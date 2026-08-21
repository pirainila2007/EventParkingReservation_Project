using System.Text.Json.Serialization;

namespace EventParkingReservation.Models
{
    public class Venue
    {
        public int VenueId { get; set; }

        public string VenueName { get; set; }
            = string.Empty;

        public string Location { get; set; }
            = string.Empty;

        public int Capacity { get; set; }

        public string Description { get; set; }
            = string.Empty;

        public string Status { get; set; }
            = "Active";


        // Prevent Venue -> Events -> Venue cycle
        [JsonIgnore]
        public ICollection<Event> Events
        {
            get;
            set;
        } = new List<Event>();
    }
}