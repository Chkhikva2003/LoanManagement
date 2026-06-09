using FluentValidation;
using LoanManagement.Application.DTOs.Auth;

namespace LoanManagement.Application.Validators;

public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().MinimumLength(3).MaximumLength(50);

        RuleFor(x => x.Password)
            .NotEmpty().MinimumLength(6).WithMessage("Password must be at least 6 characters.");
    }
}
