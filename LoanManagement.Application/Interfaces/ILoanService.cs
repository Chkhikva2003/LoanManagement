using LoanManagement.Application.DTOs.Loan;

namespace LoanManagement.Application.Interfaces;

public interface ILoanService
{
    Task<LoanResponseDto> CreateApplicationAsync(CreateLoanApplicationDto dto);
    Task<LoanResponseDto?> GetLoanByIdAsync(int id);
}
