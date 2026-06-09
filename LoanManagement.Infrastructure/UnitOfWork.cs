using LoanManagement.Application.Interfaces;
using LoanManagement.Infrastructure.Data;
using LoanManagement.Infrastructure.Repositories;

namespace LoanManagement.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public ICustomerRepository Customers { get; }
    public ILoanRepository Loans { get; }
    public IPaymentRepository Payments { get; }
    public ILoanScheduleRepository LoanSchedules { get; }
    public IAppUserRepository Users { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Customers = new CustomerRepository(context);
        Loans = new LoanRepository(context);
        Payments = new PaymentRepository(context);
        LoanSchedules = new LoanScheduleRepository(context);
        Users = new AppUserRepository(context);
    }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}