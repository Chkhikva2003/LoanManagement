using FluentValidation;
using LoanManagement.Application.DTOs.Loan;

namespace LoanManagement.Application.Validators;

public class CreateLoanApplicationValidator : AbstractValidator<CreateLoanApplicationDto>
{
    public CreateLoanApplicationValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("A valid customer ID is required.");

        RuleFor(x => x.Amount)
            .InclusiveBetween(500m, 50000m)
            .WithMessage("Loan amount must be between ₾500 and ₾50,000.");

        RuleFor(x => x.TermMonths)
            .InclusiveBetween(6, 60)
            .WithMessage("Loan term must be between 6 and 60 months.");
    }
}
