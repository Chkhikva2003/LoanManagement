namespace LoanManagement.Application.DTOs.Payment;

public class CreatePaymentDto
{
    public int LoanId { get; set; }
    public decimal Amount { get; set; }
}
