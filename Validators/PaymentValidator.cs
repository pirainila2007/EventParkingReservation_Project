using FluentValidation;
using EventParkingReservation.DTOs.Payment;

namespace EventParkingReservation.Validators
{
    public class PaymentValidator : AbstractValidator<PaymentDto>
    {
        public PaymentValidator()
        {
            RuleFor(x => x.BookingId)
                .GreaterThan(0)
                .WithMessage("Booking is required");


            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("Payment amount must be greater than zero");


            RuleFor(x => x.PaymentMethod)
                .NotEmpty()
                .WithMessage("Payment method is required");


            RuleFor(x => x.PaymentStatus)
                .NotEmpty()
                .WithMessage("Payment status is required");


            RuleFor(x => x.PaymentDate)
                .NotEmpty()
                .WithMessage("Payment date is required");
        }
    }
}