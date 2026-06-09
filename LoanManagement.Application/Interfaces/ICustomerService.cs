using LoanManagement.Application.DTOs.Customer;
using LoanManagement.Application.DTOs.Loan;

namespace LoanManagement.Application.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponseDto> CreateCustomerAsync(CreateCustomerDto dto);
    Task<CustomerResponseDto?> GetCustomerByIdAsync(int id);
    Task<IEnumerable<LoanResponseDto>> GetCustomerLoansAsync(int customerId);
}
