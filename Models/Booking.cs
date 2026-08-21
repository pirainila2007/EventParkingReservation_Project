namespace EventParkingReservation.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public string BookingNumber { get; set; }
            = string.Empty;


        public int CustomerId { get; set; }

        public int EventId { get; set; }


        public DateTime BookingDate { get; set; }
            = DateTime.Now;


        public int TotalSeats { get; set; }

        public decimal TotalAmount { get; set; }


        public string Status { get; set; }
            = "Pending";

        public string PaymentStatus { get; set; }
            = "Pending";


        public DateTime? HoldExpiresAt { get; set; }


        // Navigation
        public Customer Customer { get; set; }
            = null!;

        public Event Event { get; set; }
            = null!;


        public ICollection<BookingSeat> BookingSeats
        {
            get;
            set;
        } = new List<BookingSeat>();


        public Payment? Payment { get; set; }

        public ParkingReservation?
            ParkingReservation
        {
            get;
            set;
        }
    }
}