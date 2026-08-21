using System.Text.Json.Serialization;

namespace EventParkingReservation.Models
{
    public class Event
    {
        public int EventId { get; set; }

        public string EventName { get; set; }
            = string.Empty;

        public DateOnly EventDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public string Description { get; set; }
            = string.Empty;

        public decimal TicketPrice { get; set; }

        public decimal ParkingFee { get; set; }

        public int Capacity { get; set; }

        public string Status { get; set; }
            = "Active";


        // Foreign Keys
        public int VenueId { get; set; }

        public int CategoryId { get; set; }


        // Navigation
        public Venue Venue { get; set; }
            = null!;

        public EventCategory Category { get; set; }
            = null!;


        public ICollection<Seat> Seats
        {
            get;
            set;
        } = new List<Seat>();


        public ICollection<ParkingSlot> ParkingSlots
        {
            get;
            set;
        } = new List<ParkingSlot>();


        // Prevent Event -> Booking -> Event cycle
        [JsonIgnore]
        public ICollection<Booking> Bookings
        {
            get;
            set;
        } = new List<Booking>();
    }
}