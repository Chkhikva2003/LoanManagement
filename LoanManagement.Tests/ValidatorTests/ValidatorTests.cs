using FluentAssertions;
using LoanManagement.Application.DTOs.Customer;
using LoanManagement.Application.DTOs.Loan;
using LoanManagement.Application.DTOs.Payment;
using LoanManagement.Application.Validators;

namespace LoanManagement.Tests;

public class ValidatorTests
{
    // ── Customer ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task CustomerValidator_ValidData_PassesValidation()
    {
        var validator = new CreateCustomerValidator();
        var dto = new CreateCustomerDto
        {
            FirstName = "Giorgi",
            LastName = "Beridze",
            PersonalNumber = "01234567890",
            BirthDate = new DateTime(1990, 1, 1),
            CreditScore = 650
        };

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task CustomerValidator_EmptyFirstName_FailsValidation()
    {
        var validator = new CreateCustomerValidator();
        var dto = new CreateCustomerDto
        {
            FirstName = "",
            LastName = "Beridze",
            PersonalNumber = "01234567890",
            BirthDate = new DateTime(1990, 1, 1),
            CreditScore = 650
        };

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
    }

    [Fact]
    public async Task CustomerValidator_Under18_FailsValidation()
    {
        var validator = new CreateCustomerValidator();
        var dto = new CreateCustomerDto
        {
            FirstName = "Giorgi",
            LastName = "Beridze",
            PersonalNumber = "01234567890",
            BirthDate = DateTime.Today.AddYears(-17),
            CreditScore = 600
        };

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage.Contains("18"));
    }

    [Theory]
    [InlineData("1234")]      // too short
    [InlineData("123456789012")] // too long
    public async Task CustomerValidator_WrongPersonalNumberLength_FailsValidation(string pn)
    {
        var validator = new CreateCustomerValidator();
        var dto = new CreateCustomerDto
        {
            FirstName = "Giorgi",
            LastName = "Beridze",
            PersonalNumber = pn,
            BirthDate = new DateTime(1990, 1, 1),
            CreditScore = 650
        };

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeFalse();
    }

    // ── Loan ──────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(499)]    // below min
    [InlineData(50001)]  // above max
    public async Task LoanValidator_InvalidAmount_FailsValidation(decimal amount)
    {
        var validator = new CreateLoanApplicationValidator();
        var dto = new CreateLoanApplicationDto { CustomerId = 1, Amount = amount, TermMonths = 12 };

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Amount");
    }

    [Theory]
    [InlineData(5)]   // below min
    [InlineData(61)]  // above max
    public async Task LoanValidator_InvalidTerm_FailsValidation(int term)
    {
        var validator = new CreateLoanApplicationValidator();
        var dto = new CreateLoanApplicationDto { CustomerId = 1, Amount = 5000, TermMonths = term };

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "TermMonths");
    }

    [Fact]
    public async Task LoanValidator_ValidData_PassesValidation()
    {
        var validator = new CreateLoanApplicationValidator();
        var dto = new CreateLoanApplicationDto { CustomerId = 1, Amount = 10000, TermMonths = 24 };

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeTrue();
    }

    // ── Payment ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task PaymentValidator_ZeroAmount_FailsValidation()
    {
        var validator = new CreatePaymentValidator();
        var dto = new CreatePaymentDto { LoanId = 1, Amount = 0 };

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Amount");
    }

    [Fact]
    public async Task PaymentValidator_ValidData_PassesValidation()
    {
        var validator = new CreatePaymentValidator();
        var dto = new CreatePaymentDto { LoanId = 1, Amount = 500 };

        var result = await validator.ValidateAsync(dto);
        result.IsValid.Should().BeTrue();
    }
}