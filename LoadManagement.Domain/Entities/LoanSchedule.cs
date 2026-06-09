namespace LoadManagement.Domain.Entities;

public class LoanSchedule : BaseEntity
{
    public int LoanId { get; set; }
    public decimal PMT { get; set; } // Monthly payment amount
    public DateTime DueDate { get; set; }
    public bool IsPaid { get; set; } = false;

    public Loan Loan { get; set; } = null!;
}
