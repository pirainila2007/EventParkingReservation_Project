using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventParkingReservation.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }


        public string BookingNumber { get; set; }


        [Required]
        public int CustomerId { get; set; }


        [Required]
        public int EventId { get; set; }


        public DateTime BookingDate { get; set; }
            = DateTime.Now;


        public int TotalSeats { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }


        public string Status { get; set; }
            = "Pending";


        public string PaymentStatus { get; set; }
            = "Pending";


        public DateTime? HoldExpiresAt { get; set; }



        // Navigation

        public Customer Customer { get; set; }


        public Event Event { get; set; }


        public ICollection<BookingSeat> BookingSeats { get; set; }
            = new List<BookingSeat>();


        public Payment Payment { get; set; }


        public ParkingReservation ParkingReservation { get; set; }
    }
}