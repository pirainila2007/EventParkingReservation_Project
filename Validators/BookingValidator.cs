using FluentValidation;
using EventParkingReservation.DTOs.Booking;

namespace EventParkingReservation.Validators
{
    public class BookingValidator : AbstractValidator<CreateBookingDto>
    {
        public BookingValidator()
        {
            RuleFor(x => x.CustomerId)
                .GreaterThan(0)
                .WithMessage("Customer is required");


            RuleFor(x => x.EventId)
                .GreaterThan(0)
                .WithMessage("Event is required");


            RuleFor(x => x.TotalSeats)
                .GreaterThan(0)
                .WithMessage("Total seats must be greater than zero");


            RuleFor(x => x.TotalAmount)
                .GreaterThan(0)
                .WithMessage("Total amount must be greater than zero");


            RuleFor(x => x.Status)
                .NotEmpty()
                .WithMessage("Booking status is required");
        }
    }
}