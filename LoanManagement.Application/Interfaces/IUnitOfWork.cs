namespace LoanManagement.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICustomerRepository Customers { get; }
    ILoanRepository Loans { get; }
    IPaymentRepository Payments { get; }
    ILoanScheduleRepository LoanSchedules { get; }
    IAppUserRepository Users { get; }
    Task<int> SaveChangesAsync();
}
