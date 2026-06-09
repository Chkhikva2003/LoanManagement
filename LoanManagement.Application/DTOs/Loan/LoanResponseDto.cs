using LoadManagement.Domain.Enums;

namespace LoanManagement.Application.DTOs.Loan;

public class LoanResponseDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerFullName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }
    public decimal MonthlyPayment { get; set; }
    public LoanStatus Status { get; set; }
    public string StatusName => Status.ToString();
    public DateTime CreatedAt { get; set; }
    public List<ScheduleEntryDto> Schedule { get; set; } = new();
}
