using LoanManagement.Application.DTOs.Payment;

namespace LoanManagement.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponseDto> MakePaymentAsync(CreatePaymentDto dto);
}
