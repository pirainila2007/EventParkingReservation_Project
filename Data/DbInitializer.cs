using EventParkingReservation.Models;

using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(
            WebApplication app)
        {
            using var scope =
                app.Services.CreateScope();


            var context =
                scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();


            // =================================================
            // APPLY EXISTING EF CORE MIGRATIONS
            // =================================================

            await context.Database.MigrateAsync();


            // =================================================
            // CHECK ADMIN
            // =================================================

            var admin =
                await context.Customers
                    .FirstOrDefaultAsync(c =>
                        c.Email == "admin@gmail.com");


            // =================================================
            // CREATE ADMIN
            // =================================================

            if (admin == null)
            {
                admin = new Customer
                {
                    Name = "Admin",

                    Email = "admin@gmail.com",

                    PhoneNumber = "0771234567",

                    PasswordHash =
                        BCrypt.Net.BCrypt.HashPassword(
                            "Admin@123"),

                    Role = "Admin",

                    Status = "Active",

                    EmailVerified = true,

                    CreatedDate = DateTime.Now
                };


                await context.Customers
                    .AddAsync(admin);
            }
            else
            {
                // Old database-la Admin role/status wrong-aa
                // irunthalum correct pannum.

                admin.Role = "Admin";

                admin.Status = "Active";

                admin.EmailVerified = true;
            }


            // =================================================
            // SAVE
            // =================================================

            await context.SaveChangesAsync();
        }
    }
}