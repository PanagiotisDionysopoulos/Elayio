using FluentValidation;

namespace Elayio.DTOs.Validators
{
    public class CreateBookingDtoValidator : AbstractValidator<CreateBookingDto>
    {
        public CreateBookingDtoValidator() 
        { 
            RuleFor(x => x.ApartmentId).GreaterThan(0).WithMessage("Can't be 0");
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Can't be empty");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Can't be empty");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Can't be empty email");
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Can't be empty phone number");
            RuleFor(x => x.CheckIn).NotEmpty().WithMessage("Can't be empty");
            RuleFor(x => x.CheckOut).NotEmpty().WithMessage("Can't be empty");
        }
    }
}
