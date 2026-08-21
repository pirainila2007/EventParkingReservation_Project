using System.Text.Json.Serialization;

namespace EventParkingReservation.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int BookingId { get; set; }

        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; }
            = string.Empty;

        public string TransactionId { get; set; }
            = string.Empty;

        public string PaymentStatus { get; set; }
            = "Completed";

        public DateTime PaymentDate { get; set; }
            = DateTime.UtcNow;

        [JsonIgnore]
        public Booking Booking { get; set; }
            = null!;
    }
}