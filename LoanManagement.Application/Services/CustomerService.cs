using LoadManagement.Domain.Entities;
using LoanManagement.Application.DTOs.Customer;
using LoanManagement.Application.DTOs.Loan;
using LoanManagement.Application.Interfaces;

namespace LoanManagement.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _uow;

    public CustomerService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<CustomerResponseDto> CreateCustomerAsync(CreateCustomerDto dto)
    {
        var exists = await _uow.Customers.PersonalNumberExistsAsync(dto.PersonalNumber);
        if (exists)
            throw new InvalidOperationException($"A customer with personal number '{dto.PersonalNumber}' already exists.");

        var customer = new Customer
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PersonalNumber = dto.PersonalNumber,
            BirthDate = dto.BirthDate,
            CreditScore = dto.CreditScore
        };

        await _uow.Customers.AddAsync(customer);
        await _uow.SaveChangesAsync();

        return MapToDto(customer);
    }

    public async Task<CustomerResponseDto?> GetCustomerByIdAsync(int id)
    {
        var customer = await _uow.Customers.GetByIdAsync(id);
        return customer is null ? null : MapToDto(customer);
    }

    public async Task<IEnumerable<LoanResponseDto>> GetCustomerLoansAsync(int customerId)
    {
        var customer = await _uow.Customers.GetByIdWithLoansAsync(customerId);
        if (customer is null)
            throw new KeyNotFoundException($"Customer with id {customerId} not found.");

        return customer.Loans
            .Where(l => !l.IsDeleted)
            .Select(l => new LoanResponseDto
            {
                Id = l.Id,
                CustomerId = l.CustomerId,
                CustomerFullName = $"{customer.FirstName} {customer.LastName}",
                Amount = l.Amount,
                InterestRate = l.InterestRate,
                TermMonths = l.TermMonths,
                MonthlyPayment = l.MonthlyPayment,
                Status = l.Status,
                CreatedAt = l.CreatedAt,
                Schedule = l.Schedule
                    .Where(s => !s.IsDeleted)
                    .Select(s => new ScheduleEntryDto
                    {
                        Id = s.Id,
                        PMT = s.PMT,
                        DueDate = s.DueDate,
                        IsPaid = s.IsPaid
                    }).ToList()
            });
    }

    private static CustomerResponseDto MapToDto(Customer c) => new()
    {
        Id = c.Id,
        FirstName = c.FirstName,
        LastName = c.LastName,
        PersonalNumber = c.PersonalNumber,
        BirthDate = c.BirthDate,
        CreditScore = c.CreditScore
    };
}