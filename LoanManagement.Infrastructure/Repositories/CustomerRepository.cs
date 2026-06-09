using LoadManagement.Domain.Entities;
using LoanManagement.Application.Interfaces;
using LoanManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infrastructure.Repositories;

public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext context) : base(context) { }

    public async Task<bool> PersonalNumberExistsAsync(string personalNumber, int? excludeId = null)
    {
        var query = _dbSet.Where(c => c.PersonalNumber == personalNumber);
        if (excludeId.HasValue)
            query = query.Where(c => c.Id != excludeId.Value);
        return await query.AnyAsync();
    }

    public async Task<Customer?> GetByIdWithLoansAsync(int id) =>
        await _dbSet
            .Include(c => c.Loans.Where(l => !l.IsDeleted))
                .ThenInclude(l => l.Schedule.Where(s => !s.IsDeleted))
            .FirstOrDefaultAsync(c => c.Id == id);
}
