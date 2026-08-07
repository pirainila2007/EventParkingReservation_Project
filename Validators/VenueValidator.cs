using FluentValidation;
using EventParkingReservation.DTOs.Venue;

namespace EventParkingReservation.Validators
{
    public class VenueValidator : AbstractValidator<CreateVenueDto>
    {
        public VenueValidator()
        {
            RuleFor(x => x.VenueName)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Location)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Capacity)
                .GreaterThan(0);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
