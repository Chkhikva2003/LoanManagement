using LoadManagement.Domain.Entities;
using LoanManagement.Application.Interfaces;
using LoanManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infrastructure.Repositories;

public class LoanScheduleRepository : BaseRepository<LoanSchedule>, ILoanScheduleRepository
{
    public LoanScheduleRepository(AppDbContext context) : base(context) { }

    public async Task AddRangeAsync(IEnumerable<LoanSchedule> schedules)
    {
        await _context.LoanSchedules.AddRangeAsync(schedules);
    }

    public async Task<IEnumerable<LoanSchedule>> GetByLoanIdAsync(int loanId) =>
        await _dbSet.Where(s => s.LoanId == loanId).ToListAsync();

    public async Task<LoanSchedule?> GetNextUnpaidAsync(int loanId) =>
        await _dbSet
            .Where(s => s.LoanId == loanId && !s.IsPaid)
            .OrderBy(s => s.DueDate)
            .FirstOrDefaultAsync();
}
