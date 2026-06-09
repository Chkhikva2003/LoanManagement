using LoadManagement.Domain.Entities;

namespace LoanManagement.Application.Interfaces;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<IEnumerable<Payment>> GetByLoanIdAsync(int loanId);
}
