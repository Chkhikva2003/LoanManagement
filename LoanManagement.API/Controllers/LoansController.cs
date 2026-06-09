using FluentValidation;
using LoanManagement.Application.DTOs.Loan;
using LoanManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.API.Controllers;

/// <summary>
/// Submit and query loan applications.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;
    private readonly IValidator<CreateLoanApplicationDto> _validator;

    public LoansController(ILoanService loanService, IValidator<CreateLoanApplicationDto> validator)
    {
        _loanService = loanService;
        _validator = validator;
    }

    /// <summary>Submit a new loan application for a customer.</summary>
    /// <remarks>
    /// The loan is automatically approved or rejected based on the customer's credit score.
    /// A payment schedule is generated for approved loans.
    ///
    /// Rules:
    /// - Amount: ₾500 – ₾50,000
    /// - Term: 6 – 60 months
    /// - CreditScore &lt; 300 → Rejected; otherwise → Approved
    /// </remarks>
    /// <response code="201">Loan application created. Contains status and schedule.</response>
    /// <response code="400">Validation failed or business rule violation.</response>
    /// <response code="404">Customer not found.</response>
    [HttpPost("CreateApplication")]
    [ProducesResponseType(typeof(LoanResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateApplication([FromBody] CreateLoanApplicationDto dto)
    {
        var validation = await _validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

        var loan = await _loanService.CreateApplicationAsync(dto);
        return CreatedAtAction(nameof(GetLoan), new { id = loan.Id }, loan);
    }

    /// <summary>Get loan details and payment schedule by loan ID.</summary>
    /// <param name="id">The loan ID.</param>
    /// <response code="200">Loan details returned.</response>
    /// <response code="404">Loan not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LoanResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLoan(int id)
    {
        var loan = await _loanService.GetLoanByIdAsync(id);
        if (loan is null) return NotFound($"Loan with id {id} not found.");
        return Ok(loan);
    }
}