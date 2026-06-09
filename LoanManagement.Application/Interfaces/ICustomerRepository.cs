using LoadManagement.Domain.Entities;

namespace LoanManagement.Application.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<bool> PersonalNumberExistsAsync(string personalNumber, int? excludeId = null);
        Task<Customer?> GetByIdWithLoansAsync(int id);
    }
}
