using EventParkingReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace EventParkingReservation.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        // =====================================================
        // TABLES
        // =====================================================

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


            // =====================================================
            // PRIMARY KEYS
            // =====================================================

            modelBuilder.Entity<Customer>()
                .HasKey(c => c.CustomerId);

            modelBuilder.Entity<Venue>()
                .HasKey(v => v.VenueId);

            modelBuilder.Entity<EventCategory>()
                .HasKey(c => c.CategoryId);

            modelBuilder.Entity<Event>()
                .HasKey(e => e.EventId);

            modelBuilder.Entity<Seat>()
                .HasKey(s => s.SeatId);

            modelBuilder.Entity<Booking>()
                .HasKey(b => b.BookingId);

            modelBuilder.Entity<BookingSeat>()
                .HasKey(bs => bs.BookingSeatId);

            modelBuilder.Entity<ParkingSlot>()
                .HasKey(ps => ps.ParkingSlotId);

            modelBuilder.Entity<ParkingReservation>()
                .HasKey(pr => pr.ParkingReservationId);

            modelBuilder.Entity<Payment>()
                .HasKey(p => p.PaymentId);

            modelBuilder.Entity<Notification>()
                .HasKey(n => n.NotificationId);


            // =====================================================
            // DECIMAL PRECISION
            // Removes EF Core decimal warnings
            // =====================================================

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<BookingSeat>()
                .Property(bs => bs.SeatPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Event>()
                .Property(e => e.TicketPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Event>()
                .Property(e => e.ParkingFee)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ParkingSlot>()
                .Property(ps => ps.Fee)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Seat>()
                .Property(s => s.Price)
                .HasPrecision(18, 2);


            // =====================================================
            // EVENT -> VENUE
            // =====================================================

            modelBuilder.Entity<Event>()
                .HasOne(e => e.Venue)
                .WithMany(v => v.Events)
                .HasForeignKey(e => e.VenueId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // EVENT -> CATEGORY
            // =====================================================

            modelBuilder.Entity<Event>()
                .HasOne(e => e.Category)
                .WithMany(c => c.Events)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // EVENT -> SEATS
            // =====================================================

            modelBuilder.Entity<Seat>()
                .HasOne(s => s.Event)
                .WithMany(e => e.Seats)
                .HasForeignKey(s => s.EventId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // CUSTOMER -> BOOKINGS
            // =====================================================

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // EVENT -> BOOKINGS
            // =====================================================

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Event)
                .WithMany(e => e.Bookings)
                .HasForeignKey(b => b.EventId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // BOOKING -> BOOKING SEATS
            // =====================================================

            modelBuilder.Entity<BookingSeat>()
                .HasOne(bs => bs.Booking)
                .WithMany(b => b.BookingSeats)
                .HasForeignKey(bs => bs.BookingId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // SEAT -> BOOKING SEATS
            // =====================================================

            modelBuilder.Entity<BookingSeat>()
                .HasOne(bs => bs.Seat)
                .WithMany(s => s.BookingSeats)
                .HasForeignKey(bs => bs.SeatId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // EVENT -> PARKING SLOTS
            // =====================================================

            modelBuilder.Entity<ParkingSlot>()
                .HasOne(ps => ps.Event)
                .WithMany(e => e.ParkingSlots)
                .HasForeignKey(ps => ps.EventId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // BOOKING -> PARKING RESERVATION
            // =====================================================

            modelBuilder.Entity<ParkingReservation>()
                .HasOne(pr => pr.Booking)
                .WithOne(b => b.ParkingReservation)
                .HasForeignKey<ParkingReservation>(
                    pr => pr.BookingId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // PARKING SLOT -> PARKING RESERVATIONS
            // =====================================================

            modelBuilder.Entity<ParkingReservation>()
                .HasOne(pr => pr.ParkingSlot)
                .WithMany(ps => ps.ParkingReservations)
                .HasForeignKey(pr => pr.ParkingSlotId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // BOOKING -> PAYMENT
            // =====================================================

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(
                    p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // CUSTOMER -> NOTIFICATIONS
            // =====================================================

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Customer)
                .WithMany(c => c.Notifications)
                .HasForeignKey(n => n.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // UNIQUE CUSTOMER EMAIL
            // =====================================================

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();


            // =====================================================
            // UNIQUE BOOKING NUMBER
            // =====================================================

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingNumber)
                .IsUnique();
        }
    }
}