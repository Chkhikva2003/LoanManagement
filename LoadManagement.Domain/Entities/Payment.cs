namespace LoadManagement.Domain.Entities;

public class Payment : BaseEntity
{
    public int LoanId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    public Loan Loan { get; set; } = null!;
}
