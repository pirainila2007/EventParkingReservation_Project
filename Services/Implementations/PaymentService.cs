using EventParkingReservation.DTOs.Payment;
using EventParkingReservation.Models;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Interfaces;

namespace EventParkingReservation.Services.Implementations
{
    public class PaymentService
        : IPaymentService
    {
        private readonly IPaymentRepository _repository;

        public PaymentService(
            IPaymentRepository repository)
        {
            _repository = repository;
        }

        // ==========================================
        // GET ALL
        // ==========================================

        public async Task<IEnumerable<PaymentResponseDto>>
            GetAllAsync()
        {
            var payments =
                await _repository.GetAllAsync();

            return payments.Select(
                MapToResponse);
        }

        // ==========================================
        // GET BY ID
        // ==========================================

        public async Task<PaymentResponseDto?>
            GetByIdAsync(int id)
        {
            var payment =
                await _repository
                    .GetByIdAsync(id);

            if (payment == null)
            {
                return null;
            }

            return MapToResponse(payment);
        }

        // ==========================================
        // CREATE PAYMENT
        // ==========================================

        public async Task<PaymentResponseDto>
            AddAsync(CreatePaymentDto dto)
        {
            // Check booking exists
            var booking =
                await _repository
                    .GetBookingByIdAsync(
                        dto.BookingId);

            if (booking == null)
            {
                throw new InvalidOperationException(
                    "Booking not found");
            }

            // Check existing payment
            var existingPayment =
                await _repository
                    .GetByBookingIdAsync(
                        dto.BookingId);

            if (existingPayment != null)
            {
                throw new InvalidOperationException(
                    "Payment already exists for this booking");
            }

            // Cannot pay cancelled booking
            if (booking.Status
                .Equals(
                    "Cancelled",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Cancelled booking cannot be paid");
            }

            // Cannot pay expired booking
            if (booking.Status
                .Equals(
                    "Expired",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Expired booking cannot be paid");
            }

            if (booking.TotalAmount <= 0)
            {
                throw new InvalidOperationException(
                    "Invalid booking amount");
            }

            // Generate transaction id
            string transactionId =
                "TXN-" +
                DateTime.UtcNow
                    .ToString("yyyyMMddHHmmss") +
                "-" +
                Guid.NewGuid()
                    .ToString("N")
                    .Substring(0, 8)
                    .ToUpperInvariant();

            var payment = new Payment
            {
                BookingId =
                    booking.BookingId,

                // Amount comes from booking.
                // User cannot manually change amount.
                Amount =
                    booking.TotalAmount,

                PaymentMethod =
                    dto.PaymentMethod.Trim(),

                TransactionId =
                    transactionId,

                PaymentStatus =
                    "Completed",

                PaymentDate =
                    DateTime.UtcNow
            };

            // Update booking after successful payment
            booking.PaymentStatus = "Paid";

            booking.Status = "Confirmed";

            booking.HoldExpiresAt = null;

            // Booking is already tracked by EF Core.
            // SaveChanges inside AddAsync will save
            // both Payment and Booking changes.
            await _repository.AddAsync(payment);

            return MapToResponse(payment);
        }

        // ==========================================
        // MAP ENTITY TO RESPONSE DTO
        // ==========================================

        private static PaymentResponseDto
            MapToResponse(Payment payment)
        {
            return new PaymentResponseDto
            {
                PaymentId =
                    payment.PaymentId,

                BookingId =
                    payment.BookingId,

                Amount =
                    payment.Amount,

                PaymentMethod =
                    payment.PaymentMethod,

                TransactionId =
                    payment.TransactionId,

                PaymentStatus =
                    payment.PaymentStatus,

                PaymentDate =
                    payment.PaymentDate
            };
        }
    }
}