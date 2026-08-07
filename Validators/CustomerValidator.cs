using FluentValidation;
using EventParkingReservation.DTOs.Customer;

namespace EventParkingReservation.Validators
{
    public class CustomerValidator : AbstractValidator<CreateCustomerDto>
    {
        public CustomerValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("Customer name is required")
                .MaximumLength(100)
                .WithMessage("Name cannot exceed 100 characters");


            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required")
                .EmailAddress()
                .WithMessage("Invalid email format");


            RuleFor(x => x.Phone)
                .NotEmpty()
                .WithMessage("Phone number is required")
                .MinimumLength(10)
                .WithMessage("Phone number must contain at least 10 digits");


            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required")
                .MinimumLength(6)
                .WithMessage("Password must be minimum 6 characters");
        }
    }
}
