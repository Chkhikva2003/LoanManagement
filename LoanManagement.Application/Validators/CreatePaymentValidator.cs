using FluentValidation;
using LoanManagement.Application.DTOs.Payment;

namespace LoanManagement.Application.Validators;

public class CreatePaymentValidator : AbstractValidator<CreatePaymentDto>
{
    public CreatePaymentValidator()
    {
        RuleFor(x => x.LoanId)
            .GreaterThan(0).WithMessage("A valid loan ID is required.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Payment amount must be greater than 0.");
    }
}
