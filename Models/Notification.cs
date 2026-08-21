using System.Text.Json.Serialization;

namespace EventParkingReservation.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }

        public int CustomerId { get; set; }

        public string Message { get; set; }
            = string.Empty;

        public string Type { get; set; }
            = string.Empty;

        public bool IsRead { get; set; }
            = false;

        public DateTime CreatedDate { get; set; }
            = DateTime.UtcNow;

        [JsonIgnore]
        public Customer Customer { get; set; }
            = null!;
    }
}