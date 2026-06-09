using FluentValidation;
using LoanManagement.Application.DTOs.Customer;

namespace LoanManagement.Application.Validators;

public class CreateCustomerValidator : AbstractValidator<CreateCustomerDto>
{
    public CreateCustomerValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100);

        RuleFor(x => x.PersonalNumber)
            .NotEmpty().WithMessage("Personal number is required.")
            .Length(11).WithMessage("Personal number must be exactly 11 characters.");

        RuleFor(x => x.BirthDate)
            .NotEmpty()
            .Must(bdate => CalculateAge(bdate) >= 18)
            .WithMessage("Customer must be at least 18 years old.");

        RuleFor(x => x.CreditScore)
            .InclusiveBetween(0, 850).WithMessage("Credit score must be between 0 and 850.");
    }

    private static int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age)) age--;
        return age;
    }
}
