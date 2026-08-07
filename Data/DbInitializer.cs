using BCrypt.Net;
using EventParkingReservation.Models;

namespace EventParkingReservation.Data
{
    public static class DbInitializer
    {
        public static void Seed(WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            context.Database.EnsureCreated();

            if (!context.Customers.Any(c => c.Role == "Admin"))
            {
                var admin = new Customer
                {
                    Name = "Admin",
                    Email = "admin@gmail.com",
                    PhoneNumber = "0771234567",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = "Admin",
                    Status = "Active",
                    EmailVerified = true,
                    CreatedDate = DateTime.Now
                };

                context.Customers.Add(admin);
                context.SaveChanges();
            }
        }
    }
}