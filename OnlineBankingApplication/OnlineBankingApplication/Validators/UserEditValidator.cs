using OnlineBankingApplication.DTOs;
using FluentValidation;

namespace OnlineBankingApplication.Validators
{
    public class UserEditValidator: AbstractValidator<UserEditDTO>
    {
        public UserEditValidator()
        {
            // set first name rules
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("First name is required")
                .MinimumLength(3).WithMessage("First name must be at least 3 characters long")
                .MaximumLength(20).WithMessage("First name must be less than 20 characters long")
                .Matches(@"^[a-zA-Zα-ωΑ-Ω\s\-]+$").WithMessage("First name cannot contain numbers or special characters");


            // set last name rules
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Last name is required")
                .MinimumLength(3).WithMessage("Last name must be at least 3 characters long")
                .MaximumLength(20).WithMessage("Last name must be less than 20 characters long")
                .Matches(@"^[a-zA-Zα-ωΑ-Ω\s\-]+$").WithMessage("Last name cannot contain numbers or special characters");

            // set address rules
            RuleFor(x => x.Address).NotEmpty().WithMessage("Address is required")
                .MinimumLength(4).WithMessage("Address must be at least 4 characters long");

            // set AFM rules
            RuleFor(x => x.AFM).NotEmpty().WithMessage("AFM is required")
                .Length(9).WithMessage("AFM must be exactly 9 characters long")
                .Matches(@"^\d{9}$").WithMessage("AFM must contain only digits");

            // set phone number rules
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^\d{10}$").WithMessage("Phone number must be exactly 10 digits long and contain only digits")
                .Matches(@"^(69|21)").WithMessage("Phone number must start either with '69' or '21'"); 

            // set email rules
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format: Missing '@' or '.com' ");
        }
    }
}
