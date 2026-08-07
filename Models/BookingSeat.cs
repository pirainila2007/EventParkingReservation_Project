using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventParkingReservation.Models
{
    public class BookingSeat
    {

        [Key]
        public int BookingSeatId { get; set; }



        public int BookingId { get; set; }



        public int SeatId { get; set; }



        [Column(TypeName = "decimal(18,2)")]
        public decimal SeatPrice { get; set; }



        public string Status { get; set; }
            = "Reserved";



        public DateTime CreatedDate { get; set; }
            = DateTime.Now;



        // Navigation

        public Booking Booking { get; set; }


        public Seat Seat { get; set; }
    }
}