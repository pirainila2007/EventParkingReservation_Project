using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EventParkingReservation.Models
{
    public class EventCategory
    {
        [Key]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
            = string.Empty;

        public string Description { get; set; }
            = string.Empty;

        public string Status { get; set; }
            = "Active";


        // Prevent Category -> Events -> Category cycle
        [JsonIgnore]
        public ICollection<Event> Events
        {
            get;
            set;
        } = new List<Event>();
    }
}