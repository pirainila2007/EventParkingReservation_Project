using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.Models
{
    public class Seat
    {
        [Key]
        public int SeatId { get; set; }



        public int EventId { get; set; }



        public string SeatNumber { get; set; }



        public string SeatType { get; set; }
        // VIP / Normal



        public decimal Price { get; set; }



        public string Status { get; set; }
        // Available / Reserved



        // Navigation

        public Event Event { get; set; }



        public ICollection<BookingSeat> BookingSeats { get; set; }
            = new List<BookingSeat>();
    }
}