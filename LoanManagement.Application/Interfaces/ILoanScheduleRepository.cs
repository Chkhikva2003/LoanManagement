using LoadManagement.Domain.Entities;

namespace LoanManagement.Application.Interfaces;

public interface ILoanScheduleRepository : IRepository<LoanSchedule>
{
    Task AddRangeAsync(IEnumerable<LoanSchedule> schedules);
    Task<IEnumerable<LoanSchedule>> GetByLoanIdAsync(int loanId);
    Task<LoanSchedule?> GetNextUnpaidAsync(int loanId);
}
