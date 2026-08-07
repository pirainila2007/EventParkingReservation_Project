using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }


        public int CustomerId { get; set; }


        [Required]
        public string Message { get; set; }


        public string Type { get; set; }
        // Booking / Payment / Event Update


        public bool IsRead { get; set; }
            = false;


        public DateTime CreatedDate { get; set; }
            = DateTime.Now;



        // Navigation

        public Customer Customer { get; set; }
    }
}