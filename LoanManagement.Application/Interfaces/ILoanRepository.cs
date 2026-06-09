using LoadManagement.Domain.Entities;

namespace LoanManagement.Application.Interfaces;

public interface ILoanRepository : IRepository<Loan>
{
    Task<Loan?> GetByIdWithDetailsAsync(int id);
    Task<IEnumerable<Loan>> GetByCustomerIdAsync(int customerId);
}
