using LoadManagement.Domain.Entities;
using LoadManagement.Domain.Enums;
using LoanManagement.Application.DTOs.Payment;
using LoanManagement.Application.Interfaces;

namespace LoanManagement.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _uow;

    public PaymentService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<PaymentResponseDto> MakePaymentAsync(CreatePaymentDto dto)
    {
        var loan = await _uow.Loans.GetByIdWithDetailsAsync(dto.LoanId)
            ?? throw new KeyNotFoundException($"Loan with id {dto.LoanId} not found.");

        if (loan.Status == LoanStatus.Closed)
            throw new InvalidOperationException("Cannot make a payment on a closed loan.");

        if (loan.Status == LoanStatus.Rejected || loan.Status == LoanStatus.Pending)
            throw new InvalidOperationException($"Loan is in '{loan.Status}' status and cannot receive payments.");

        // Record payment
        var payment = new Payment
        {
            LoanId = dto.LoanId,
            Amount = dto.Amount,
            PaymentDate = DateTime.UtcNow
        };

        await _uow.Payments.AddAsync(payment);

        // Mark the next unpaid schedule entry as paid
        var nextUnpaid = await _uow.LoanSchedules.GetNextUnpaidAsync(dto.LoanId);
        if (nextUnpaid is not null)
        {
            nextUnpaid.IsPaid = true;
            await _uow.LoanSchedules.UpdateAsync(nextUnpaid);
        }

        // Check if all schedule entries are paid → close the loan
        var allSchedules = await _uow.LoanSchedules.GetByLoanIdAsync(dto.LoanId);
        var allPaid = allSchedules.All(s => s.IsPaid || s.IsDeleted);
        if (allPaid)
        {
            loan.Status = LoanStatus.Closed;
            await _uow.Loans.UpdateAsync(loan);
        }

        await _uow.SaveChangesAsync();

        return new PaymentResponseDto
        {
            Id = payment.Id,
            LoanId = payment.LoanId,
            Amount = payment.Amount,
            PaymentDate = payment.PaymentDate
        };
    }
}