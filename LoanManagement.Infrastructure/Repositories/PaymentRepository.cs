using LoadManagement.Domain.Entities;
using LoanManagement.Application.Interfaces;
using LoanManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Infrastructure.Repositories;

public class PaymentRepository : BaseRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Payment>> GetByLoanIdAsync(int loanId) =>
        await _dbSet.Where(p => p.LoanId == loanId).ToListAsync();
}
