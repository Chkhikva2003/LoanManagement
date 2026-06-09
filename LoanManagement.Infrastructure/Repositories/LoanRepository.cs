using LoadManagement.Domain.Entities;
using LoanManagement.Application.Interfaces;
using LoanManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infrastructure.Repositories;

public class LoanRepository : BaseRepository<Loan>, ILoanRepository
{
    public LoanRepository(AppDbContext context) : base(context) { }

    public async Task<Loan?> GetByIdWithDetailsAsync(int id) =>
        await _dbSet
            .Include(l => l.Customer)
            .Include(l => l.Payments.Where(p => !p.IsDeleted))
            .Include(l => l.Schedule.Where(s => !s.IsDeleted))
            .FirstOrDefaultAsync(l => l.Id == id);

    public async Task<IEnumerable<Loan>> GetByCustomerIdAsync(int customerId) =>
        await _dbSet
            .Include(l => l.Schedule.Where(s => !s.IsDeleted))
            .Where(l => l.CustomerId == customerId)
            .ToListAsync();
}
