namespace EventParkingReservation.DTOs.Notification
{
    public class NotificationResponseDto
    {
        public int NotificationId { get; set; }

        public int CustomerId { get; set; }

        public string Message { get; set; }
            = string.Empty;

        public string Type { get; set; }
            = string.Empty;

        public bool IsRead { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}