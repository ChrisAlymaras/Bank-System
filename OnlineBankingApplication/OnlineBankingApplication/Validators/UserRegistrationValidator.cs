using FluentValidation;
using OnlineBankingApplication.DTOs;
namespace OnlineBankingApplication.Validators;

// This class is used to validate admin's entries when creating new users
// Instead of writting [required] and other validation attributes to every field, 
// we can use this class to validate and clear the code in Register.cshtml.cs, UserRegistrationDTO and ApplicationUser files  

public class UserRegistrationValidator:AbstractValidator<UserRegistrationDTO>
{
    
    public UserRegistrationValidator()
    {
        //set first name rules
        RuleFor(x=>x.FirstName).NotEmpty().WithMessage("First name is required")
            .MinimumLength(3).WithMessage("First name must be at least 3 characters long")
            .MaximumLength(20).WithMessage("First name must be less than 20 characters long")
            .Matches(@"^[a-zA-Zα-ωΑ-Ω\s\-]+$").WithMessage("First name cannot contain numbers or special characters");


        //set last name rules
        RuleFor(x=>x.LastName).NotEmpty().WithMessage("Last name is required")
            .MinimumLength(3).WithMessage("Last name must be at least 3 characters long")
            .MaximumLength(20).WithMessage("Last name must be less than 20 characters long")
            .Matches(@"^[a-zA-Zα-ωΑ-Ω\s\-]+$").WithMessage("Last name cannot contain numbers or special characters");

        // set address rules
        RuleFor(x=>x.Address).NotEmpty().WithMessage("Address is required")
            .MinimumLength(4).WithMessage("Address must be at least 4 characters long");

        //set AFM rules
        RuleFor(x=>x.AFM).NotEmpty().WithMessage("AFM is required")
            .Length(9).WithMessage("AFM must be exactly 9 characters long")
            .Matches(@"^\d{9}$").WithMessage("AFM must contain only digits");
        
        // set phone number rules
        RuleFor(x=>x.PhoneNumber).NotEmpty().WithMessage("Phone number is required")
            .Matches(@"^\d{10}$").WithMessage("Phone number must be exactly 10 digits long and contain only digits")
            .Matches(@"^(69|21)").WithMessage("Phone number must start either with '69' or '21'");

        // set role rules
        RuleFor(x => x.SelectedRole).NotEmpty().WithMessage("User role is required");

        // set email rules
        RuleFor(x=>x.Email).NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format: Missing '@' or '.com' ");

        //set password rules
        RuleFor(x=>x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long")
            .Matches(@"[A-Z]+").WithMessage("Password must contain at least one uppercase letter")
            .Matches(@"[a-z]+").WithMessage("Password must contain at least one lowercase letter")
            .Matches(@"[0-9]+").WithMessage("Password must contain at least one digit")
            .Matches(@"[\W_]+").WithMessage("Password must contain at least one special character");
    }
}
