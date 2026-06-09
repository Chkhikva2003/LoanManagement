using LoadManagement.Domain.Entities;
using LoadManagement.Domain.Enums;
using LoanManagement.Application.DTOs.Loan;
using LoanManagement.Application.Interfaces;

namespace LoanManagement.Application.Services;

public class LoanService : ILoanService
{
    private readonly IUnitOfWork _uow;

    public LoanService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<LoanResponseDto> CreateApplicationAsync(CreateLoanApplicationDto dto)
    {
        var customer = await _uow.Customers.GetByIdAsync(dto.CustomerId)
            ?? throw new KeyNotFoundException($"Customer with id {dto.CustomerId} not found.");

        // Age check
        var age = CalculateAge(customer.BirthDate);
        if (age < 18)
            throw new InvalidOperationException("Customer must be at least 18 years old to apply for a loan.");

        // Determine interest rate based on credit score (simple tiered model)
        var interestRate = GetInterestRate(customer.CreditScore);

        // Determine loan status
        var status = customer.CreditScore < 300 ? LoanStatus.Rejected : LoanStatus.Approved;

        // Calculate monthly payment (PMT formula)
        var monthlyPayment = status == LoanStatus.Approved
            ? CalculatePMT(dto.Amount, interestRate, dto.TermMonths)
            : 0m;

        var loan = new Loan
        {
            CustomerId = dto.CustomerId,
            Amount = dto.Amount,
            InterestRate = interestRate,
            TermMonths = dto.TermMonths,
            MonthlyPayment = monthlyPayment,
            Status = status,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Loans.AddAsync(loan);
        await _uow.SaveChangesAsync();

        // Generate payment schedule only for approved loans
        if (status == LoanStatus.Approved)
        {
            var schedules = GenerateSchedule(loan);
            await _uow.LoanSchedules.AddRangeAsync(schedules);
            await _uow.SaveChangesAsync();
        }

        var savedLoan = await _uow.Loans.GetByIdWithDetailsAsync(loan.Id);
        return MapToDto(savedLoan!);
    }

    public async Task<LoanResponseDto?> GetLoanByIdAsync(int id)
    {
        var loan = await _uow.Loans.GetByIdWithDetailsAsync(id);
        return loan is null ? null : MapToDto(loan);
    }

    // --- Helpers ---

    private static int CalculateAge(DateTime birthDate)
    {
        var today = DateTime.Today;
        var age = today.Year - birthDate.Year;
        if (birthDate.Date > today.AddYears(-age)) age--;
        return age;
    }

    private static decimal GetInterestRate(int creditScore) => creditScore switch
    {
        >= 700 => 8.0m,
        >= 500 => 12.0m,
        >= 300 => 18.0m,
        _ => 24.0m   // Will be rejected anyway, but we store a rate
    };

    /// <summary>
    /// Standard annuity PMT formula:
    /// PMT = P * [r(1+r)^n] / [(1+r)^n - 1]
    /// where r = monthly interest rate, n = term months, P = principal
    /// </summary>
    private static decimal CalculatePMT(decimal principal, decimal annualRate, int termMonths)
    {
        if (annualRate == 0) return principal / termMonths;

        var r = (double)(annualRate / 100m / 12m);
        var n = termMonths;
        var pow = Math.Pow(1 + r, n);
        var pmt = (double)principal * (r * pow) / (pow - 1);
        return Math.Round((decimal)pmt, 2);
    }

    private static List<LoanSchedule> GenerateSchedule(Loan loan)
    {
        var schedules = new List<LoanSchedule>();
        var dueDate = loan.CreatedAt.AddMonths(1);

        for (int i = 0; i < loan.TermMonths; i++)
        {
            schedules.Add(new LoanSchedule
            {
                LoanId = loan.Id,
                PMT = loan.MonthlyPayment,
                DueDate = dueDate.AddMonths(i),
                IsPaid = false
            });
        }
        return schedules;
    }

    private static LoanResponseDto MapToDto(Loan l) => new()
    {
        Id = l.Id,
        CustomerId = l.CustomerId,
        CustomerFullName = $"{l.Customer.FirstName} {l.Customer.LastName}",
        Amount = l.Amount,
        InterestRate = l.InterestRate,
        TermMonths = l.TermMonths,
        MonthlyPayment = l.MonthlyPayment,
        Status = l.Status,
        CreatedAt = l.CreatedAt,
        Schedule = l.Schedule
            .Where(s => !s.IsDeleted)
            .OrderBy(s => s.DueDate)
            .Select(s => new ScheduleEntryDto
            {
                Id = s.Id,
                PMT = s.PMT,
                DueDate = s.DueDate,
                IsPaid = s.IsPaid
            }).ToList()
    };
}
