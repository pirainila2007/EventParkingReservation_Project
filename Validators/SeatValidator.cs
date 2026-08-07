using FluentValidation;
using EventParkingReservation.DTOs.Seat;

namespace EventParkingReservation.Validators
{
    public class SeatValidator : AbstractValidator<CreateSeatDto>
    {
        public SeatValidator()
        {
            RuleFor(x => x.EventId)
                .GreaterThan(0)
                .WithMessage("Event is required");


            RuleFor(x => x.SeatNumber)
                .NotEmpty()
                .WithMessage("Seat number is required");
        }
    }
}
