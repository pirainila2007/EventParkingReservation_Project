using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventParkingReservation.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }


        public int BookingId { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }


        public string PaymentMethod { get; set; }
        // Card / Cash / Online


        public string TransactionId { get; set; }


        public string PaymentStatus { get; set; }
            = "Pending";


        public DateTime PaymentDate { get; set; }
            = DateTime.Now;



        // Navigation

        public Booking Booking { get; set; }
    }
}