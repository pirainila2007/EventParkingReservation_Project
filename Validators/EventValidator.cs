using FluentValidation;
using EventParkingReservation.DTOs.Event;

namespace EventParkingReservation.Validators
{
    public class EventValidator : AbstractValidator<CreateEventDto>
    {
        public EventValidator()
        {
            RuleFor(x => x.EventName)
                .NotEmpty()
                .WithMessage("Event name is required");


            RuleFor(x => x.EventDate)
                .NotEmpty()
                .WithMessage("Event date is required")
                .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("Event date must be today or a future date");


            RuleFor(x => x.EndTime)
                .GreaterThan(x => x.StartTime)
                .WithMessage("End time must be after start time");


            RuleFor(x => x.TicketPrice)
                .GreaterThan(0)
                .WithMessage("Ticket price must be greater than zero");


            RuleFor(x => x.Capacity)
                .GreaterThan(0)
                .WithMessage("Capacity must be greater than zero");


            RuleFor(x => x.VenueId)
                .GreaterThan(0)
                .WithMessage("Venue is required");


            RuleFor(x => x.CategoryId)
                .GreaterThan(0)
                .WithMessage("Category is required");
        }
    }
}
