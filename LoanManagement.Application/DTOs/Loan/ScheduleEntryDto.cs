namespace LoanManagement.Application.DTOs.Loan;

public class ScheduleEntryDto
{
    public int Id { get; set; }
    public decimal PMT { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsPaid { get; set; }
}
