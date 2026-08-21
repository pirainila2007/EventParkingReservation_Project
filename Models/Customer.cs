using System.Text.Json.Serialization;

namespace EventParkingReservation.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string Name { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public string PhoneNumber { get; set; }
            = string.Empty;

        public string PasswordHash { get; set; }
            = string.Empty;

        public string Role { get; set; }
            = "Customer";

        public string Status { get; set; }
            = "Active";

        public DateTime CreatedDate { get; set; }
            = DateTime.Now;

        public bool EmailVerified { get; set; }


        public string? EmailVerificationToken
        {
            get;
            set;
        }

        public DateTime?
            EmailVerificationTokenExpiresAt
        {
            get;
            set;
        }


        public string? PasswordResetToken
        {
            get;
            set;
        }

        public DateTime?
            PasswordResetTokenExpiresAt
        {
            get;
            set;
        }


        // Prevent Customer -> Bookings -> Customer cycle
        [JsonIgnore]
        public ICollection<Booking> Bookings
        {
            get;
            set;
        } = new List<Booking>();


        public ICollection<Notification> Notifications
        {
            get;
            set;
        } = new List<Notification>();
    }
}