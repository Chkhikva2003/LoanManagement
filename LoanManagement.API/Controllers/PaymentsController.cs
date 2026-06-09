using FluentValidation;
using LoanManagement.Application.DTOs.Payment;
using LoanManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers;

/// <summary>
/// Record loan payments.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly IValidator<CreatePaymentDto> _validator;

    public PaymentsController(IPaymentService paymentService, IValidator<CreatePaymentDto> validator)
    {
        _paymentService = paymentService;
        _validator = validator;
    }

    /// <summary>Make a payment on an active loan.</summary>
    /// <remarks>
    /// - The next unpaid schedule entry is automatically marked as paid.
    /// - When all entries are paid the loan status changes to Closed.
    /// - Payments on Closed, Rejected, or Pending loans are not allowed.
    /// </remarks>
    /// <response code="201">Payment recorded successfully.</response>
    /// <response code="400">Validation failed or loan cannot receive payments.</response>
    /// <response code="404">Loan not found.</response>
    [HttpPost]
    [ProducesResponseType(typeof(PaymentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MakePayment([FromBody] CreatePaymentDto dto)
    {
        var validation = await _validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var payment = await _paymentService.MakePaymentAsync(dto);
        return CreatedAtAction(nameof(MakePayment), new { id = payment.Id }, payment);
    }
}