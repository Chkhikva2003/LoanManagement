namespace LoanManagement.Application.DTOs.Loan;

public class CreateLoanApplicationDto
{
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public int TermMonths { get; set; }
}
