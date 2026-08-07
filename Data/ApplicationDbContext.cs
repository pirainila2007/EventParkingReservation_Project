using Microsoft.EntityFrameworkCore;
using EventParkingReservation.Models;

namespace EventParkingReservation.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }



        // Tables

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Venue> Venues { get; set; }

        public DbSet<Event> Events { get; set; }

        public DbSet<EventCategory> EventCategories { get; set; }

        public DbSet<Seat> Seats { get; set; }

        public DbSet<Booking> Bookings { get; set; }

        public DbSet<BookingSeat> BookingSeats { get; set; }

        public DbSet<ParkingSlot> ParkingSlots { get; set; }

        public DbSet<ParkingReservation> ParkingReservations { get; set; }

        public DbSet<Payment> Payments { get; set; }

        public DbSet<Notification> Notifications { get; set; }



        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);



            // Event - Venue
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Venue)
                .WithMany(v => v.Events)
                .HasForeignKey(e => e.VenueId)
                .OnDelete(DeleteBehavior.Restrict);



            // Event - Category
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Category)
                .WithMany(c => c.Events)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);



            // Event - Seat
            modelBuilder.Entity<Seat>()
                .HasOne(s => s.Event)
                .WithMany(e => e.Seats)
                .HasForeignKey(s => s.EventId)
                .OnDelete(DeleteBehavior.Cascade);



            // Customer - Booking
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);



            // Event - Booking
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Event)
                .WithMany(e => e.Bookings)
                .HasForeignKey(b => b.EventId)
                .OnDelete(DeleteBehavior.Restrict);



            // Booking - BookingSeat
            modelBuilder.Entity<BookingSeat>()
                .HasOne(bs => bs.Booking)
                .WithMany(b => b.BookingSeats)
                .HasForeignKey(bs => bs.BookingId)
                .OnDelete(DeleteBehavior.Cascade);



            // Seat - BookingSeat
            modelBuilder.Entity<BookingSeat>()
                .HasOne(bs => bs.Seat)
                .WithMany(s => s.BookingSeats)
                .HasForeignKey(bs => bs.SeatId)
                .OnDelete(DeleteBehavior.Restrict);



            // Event - ParkingSlot
            modelBuilder.Entity<ParkingSlot>()
                .HasOne(p => p.Event)
                .WithMany(e => e.ParkingSlots)
                .HasForeignKey(p => p.EventId)
                .OnDelete(DeleteBehavior.Cascade);



            // Booking - ParkingReservation
            modelBuilder.Entity<ParkingReservation>()
                .HasOne(pr => pr.Booking)
                .WithOne(b => b.ParkingReservation)
                .HasForeignKey<ParkingReservation>(pr => pr.BookingId)
                .OnDelete(DeleteBehavior.Cascade);



            // ParkingSlot - ParkingReservation
            modelBuilder.Entity<ParkingReservation>()
                .HasOne(pr => pr.ParkingSlot)
                .WithMany(ps => ps.ParkingReservations)
                .HasForeignKey(pr => pr.ParkingSlotId)
                .OnDelete(DeleteBehavior.Restrict);



            // Booking - Payment
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);



            // Customer - Notification
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Customer)
                .WithMany(c => c.Notifications)
                .HasForeignKey(n => n.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);



            // Customer email must be unique (BRD Module 1 business rule)
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();



            // Booking number must be unique
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingNumber)
                .IsUnique();

        }
    }
}