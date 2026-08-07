using System.ComponentModel.DataAnnotations;

namespace EventParkingReservation.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }


        [Required]
        public string Name { get; set; }


        [Required]
        public string Email { get; set; }


        [Required]
        public string PhoneNumber { get; set; }


        [Required]
        public string PasswordHash { get; set; }

        public string Role { get; set; } = "Customer";


        public string Status { get; set; }
            = "Active";


        public DateTime CreatedDate { get; set; }
            = DateTime.Now;


        public bool EmailVerified { get; set; }
            = false;


        public string? EmailVerificationToken { get; set; }


        public DateTime? EmailVerificationTokenExpiresAt { get; set; }


        public string? PasswordResetToken { get; set; }


        public DateTime? PasswordResetTokenExpiresAt { get; set; }



        // Navigation

        public ICollection<Booking> Bookings { get; set; }
            = new List<Booking>();


        public ICollection<Notification> Notifications { get; set; }
            = new List<Notification>();
    }
}