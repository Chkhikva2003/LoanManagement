using FluentAssertions;
using LoadManagement.Domain.Entities;
using LoadManagement.Domain.Enums;
using LoanManagement.Application.DTOs.Payment;
using LoanManagement.Application.Interfaces;
using LoanManagement.Application.Services;
using Moq;

namespace LoanManagement.Tests;

public class PaymentServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILoanRepository> _loanRepoMock;
    private readonly Mock<IPaymentRepository> _paymentRepoMock;
    private readonly Mock<ILoanScheduleRepository> _scheduleRepoMock;
    private readonly PaymentService _sut;

    public PaymentServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loanRepoMock = new Mock<ILoanRepository>();
        _paymentRepoMock = new Mock<IPaymentRepository>();
        _scheduleRepoMock = new Mock<ILoanScheduleRepository>();

        _uowMock.Setup(u => u.Loans).Returns(_loanRepoMock.Object);
        _uowMock.Setup(u => u.Payments).Returns(_paymentRepoMock.Object);
        _uowMock.Setup(u => u.LoanSchedules).Returns(_scheduleRepoMock.Object);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        _sut = new PaymentService(_uowMock.Object);
    }

    [Fact]
    public async Task MakePayment_WhenLoanNotFound_ThrowsKeyNotFoundException()
    {
        _loanRepoMock.Setup(r => r.GetByIdWithDetailsAsync(99)).ReturnsAsync((Loan?)null);

        var act = async () => await _sut.MakePaymentAsync(new CreatePaymentDto { LoanId = 99, Amount = 500 });

        await act.Should().ThrowAsync<KeyNotFoundException>().WithMessage("*99*");
    }

    [Fact]
    public async Task MakePayment_WhenLoanIsClosed_ThrowsInvalidOperationException()
    {
        _loanRepoMock.Setup(r => r.GetByIdWithDetailsAsync(1)).ReturnsAsync(new Loan
        {
            Id = 1,
            Status = LoanStatus.Closed,
            Customer = new Customer(),
            Schedule = new List<LoanSchedule>(),
            Payments = new List<Payment>()
        });

        var act = async () => await _sut.MakePaymentAsync(new CreatePaymentDto { LoanId = 1, Amount = 500 });

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*closed loan*");
    }

    [Fact]
    public async Task MakePayment_ValidLoan_ReturnsPaymentDto()
    {
        var schedule = new List<LoanSchedule>
        {
            new() { Id = 1, LoanId = 1, PMT = 500, DueDate = DateTime.UtcNow.AddMonths(1), IsPaid = false }
        };

        _loanRepoMock.Setup(r => r.GetByIdWithDetailsAsync(1)).ReturnsAsync(new Loan
        {
            Id = 1,
            Status = LoanStatus.Approved,
            Customer = new Customer { FirstName = "A", LastName = "B" },
            Schedule = schedule,
            Payments = new List<Payment>()
        });

        _paymentRepoMock.Setup(r => r.AddAsync(It.IsAny<Payment>()))
            .Callback<Payment>(p => p.Id = 42)
            .ReturnsAsync((Payment p) => p);

        _scheduleRepoMock.Setup(r => r.GetNextUnpaidAsync(1)).ReturnsAsync(schedule[0]);
        _scheduleRepoMock.Setup(r => r.GetByLoanIdAsync(1)).ReturnsAsync(schedule);
        _scheduleRepoMock.Setup(r => r.UpdateAsync(It.IsAny<LoanSchedule>())).Returns(Task.CompletedTask);

        var result = await _sut.MakePaymentAsync(new CreatePaymentDto { LoanId = 1, Amount = 500 });

        result.Should().NotBeNull();
        result.Id.Should().Be(42);
        result.Amount.Should().Be(500);
        result.LoanId.Should().Be(1);
    }

    [Fact]
    public async Task MakePayment_WhenAllSchedulesPaid_ClosesLoan()
    {
        var schedule = new List<LoanSchedule>
        {
            new() { Id = 1, LoanId = 1, PMT = 500, DueDate = DateTime.UtcNow, IsPaid = true }
        };

        var loan = new Loan
        {
            Id = 1,
            Status = LoanStatus.Approved,
            Customer = new Customer { FirstName = "A", LastName = "B" },
            Schedule = schedule,
            Payments = new List<Payment>()
        };

        _loanRepoMock.Setup(r => r.GetByIdWithDetailsAsync(1)).ReturnsAsync(loan);
        _paymentRepoMock.Setup(r => r.AddAsync(It.IsAny<Payment>()))
            .Callback<Payment>(p => p.Id = 1)
            .ReturnsAsync((Payment p) => p);

        _scheduleRepoMock.Setup(r => r.GetNextUnpaidAsync(1)).ReturnsAsync((LoanSchedule?)null);
        _scheduleRepoMock.Setup(r => r.GetByLoanIdAsync(1)).ReturnsAsync(schedule);

        await _sut.MakePaymentAsync(new CreatePaymentDto { LoanId = 1, Amount = 500 });

        loan.Status.Should().Be(LoanStatus.Closed);
        _loanRepoMock.Verify(r => r.UpdateAsync(It.Is<Loan>(l => l.Status == LoanStatus.Closed)), Times.Once);
    }
}