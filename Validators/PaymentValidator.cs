using EventParkingReservation.DTOs.Payment;
using FluentValidation;

namespace EventParkingReservation.Validators
{
    public class PaymentValidator
        : AbstractValidator<CreatePaymentDto>
    {
        public PaymentValidator()
        {
            RuleFor(x => x.BookingId)
                .GreaterThan(0)
                .WithMessage("Valid BookingId is required");

            RuleFor(x => x.PaymentMethod)
                .NotEmpty()
                .WithMessage("Payment method is required")
                .MaximumLength(50)
                .WithMessage("Payment method cannot exceed 50 characters");
        }
    }
}