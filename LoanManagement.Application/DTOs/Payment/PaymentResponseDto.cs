namespace LoanManagement.Application.DTOs.Payment;

public class PaymentResponseDto
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
}
