using Castle.Core.Resource;
using FluentAssertions;
using LoadManagement.Domain.Entities;
using LoadManagement.Domain.Enums;
using LoanManagement.Application.DTOs.Loan;
using LoanManagement.Application.Interfaces;
using LoanManagement.Application.Services;
using Moq;

namespace LoanManagement.Tests;

public class LoanServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILoanRepository> _loanRepoMock;
    private readonly Mock<ICustomerRepository> _customerRepoMock;
    private readonly Mock<ILoanScheduleRepository> _scheduleRepoMock;
    private readonly LoanService _sut;

    public LoanServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loanRepoMock = new Mock<ILoanRepository>();
        _customerRepoMock = new Mock<ICustomerRepository>();
        _scheduleRepoMock = new Mock<ILoanScheduleRepository>();

        _uowMock.Setup(u => u.Loans).Returns(_loanRepoMock.Object);
        _uowMock.Setup(u => u.Customers).Returns(_customerRepoMock.Object);
        _uowMock.Setup(u => u.LoanSchedules).Returns(_scheduleRepoMock.Object);
        _uowMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        _sut = new LoanService(_uowMock.Object);
    }

    // ── CreateApplication ─────────────────────────────────────────────────────

    [Fact]
    public async Task CreateApplication_WhenCustomerNotFound_ThrowsKeyNotFoundException()
    {
        _customerRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Customer?)null);

        var act = async () => await _sut.CreateApplicationAsync(new CreateLoanApplicationDto
        {
            CustomerId = 99,
            Amount = 1000,
            TermMonths = 12
        });

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*99*");
    }

    [Fact]
    public async Task CreateApplication_WhenCustomerUnder18_ThrowsInvalidOperationException()
    {
        var underage = new Customer
        {
            Id = 1,
            FirstName = "Young",
            LastName = "Person",
            BirthDate = DateTime.Today.AddYears(-17),
            CreditScore = 600
        };

        _customerRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(underage);

        var act = async () => await _sut.CreateApplicationAsync(new CreateLoanApplicationDto
        {
            CustomerId = 1,
            Amount = 5000,
            TermMonths = 12
        });

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*18 years old*");
    }

    [Fact]
    public async Task CreateApplication_WhenCreditScoreBelow300_StatusIsRejected()
    {
        var customer = MakeAdultCustomer(creditScore: 250);
        _customerRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);

        var savedLoan = new Loan
        {
            Id = 10,
            CustomerId = 1,
            Customer = customer,
            Amount = 5000,
            InterestRate = 24,
            TermMonths = 12,
            MonthlyPayment = 0,
            Status = LoanStatus.Rejected,
            Schedule = new List<LoanSchedule>()
        };

        _loanRepoMock.Setup(r => r.AddAsync(It.IsAny<Loan>()))
            .Callback<Loan>(l => l.Id = 10)
            .ReturnsAsync((Loan l) => l);

        _loanRepoMock.Setup(r => r.GetByIdWithDetailsAsync(10)).ReturnsAsync(savedLoan);

        var result = await _sut.CreateApplicationAsync(new CreateLoanApplicationDto
        {
            CustomerId = 1,
            Amount = 5000,
            TermMonths = 12
        });

        result.Status.Should().Be(LoanStatus.Rejected);
        _scheduleRepoMock.Verify(r => r.AddRangeAsync(It.IsAny<IEnumerable<LoanSchedule>>()), Times.Never);
    }

    [Fact]
    public async Task CreateApplication_WhenCreditScoreAbove300_StatusIsApproved_AndScheduleCreated()
    {
        var customer = MakeAdultCustomer(creditScore: 650);
        _customerRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);

        var savedLoan = new Loan
        {
            Id = 11,
            CustomerId = 1,
            Customer = customer,
            Amount = 5000,
            InterestRate = 12,
            TermMonths = 12,
            MonthlyPayment = 443.21m,
            Status = LoanStatus.Approved,
            Schedule = Enumerable.Range(1, 12).Select(i => new LoanSchedule
            {
                Id = i,
                LoanId = 11,
                PMT = 443.21m,
                DueDate = DateTime.UtcNow.AddMonths(i),
                IsPaid = false
            }).ToList()
        };

        _loanRepoMock.Setup(r => r.AddAsync(It.IsAny<Loan>()))
            .Callback<Loan>(l => l.Id = 11)
            .ReturnsAsync((Loan l) => l);

        _loanRepoMock.Setup(r => r.GetByIdWithDetailsAsync(11)).ReturnsAsync(savedLoan);

        var result = await _sut.CreateApplicationAsync(new CreateLoanApplicationDto
        {
            CustomerId = 1,
            Amount = 5000,
            TermMonths = 12
        });

        result.Status.Should().Be(LoanStatus.Approved);
        result.MonthlyPayment.Should().BeGreaterThan(0);
        result.Schedule.Should().HaveCount(12);

        _scheduleRepoMock.Verify(r => r.AddRangeAsync(It.IsAny<IEnumerable<LoanSchedule>>()), Times.Once);
    }

    // ── GetLoanById ───────────────────────────────────────────────────────────

    [Fact]
    public async Task GetLoanById_WhenExists_ReturnsDto()
    {
        var customer = MakeAdultCustomer(creditScore: 700);
        var loan = new Loan
        {
            Id = 1,
            CustomerId = 1,
            Customer = customer,
            Amount = 10000,
            InterestRate = 8,
            TermMonths = 24,
            MonthlyPayment = 452.27m,
            Status = LoanStatus.Approved,
            Schedule = new List<LoanSchedule>()
        };

        _loanRepoMock.Setup(r => r.GetByIdWithDetailsAsync(1)).ReturnsAsync(loan);

        var result = await _sut.GetLoanByIdAsync(1);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Amount.Should().Be(10000);
    }

    [Fact]
    public async Task GetLoanById_WhenNotFound_ReturnsNull()
    {
        _loanRepoMock.Setup(r => r.GetByIdWithDetailsAsync(999)).ReturnsAsync((Loan?)null);

        var result = await _sut.GetLoanByIdAsync(999);

        result.Should().BeNull();
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private static Customer MakeAdultCustomer(int creditScore) => new()
    {
        Id = 1,
        FirstName = "Test",
        LastName = "User",
        PersonalNumber = "01234567890",
        BirthDate = DateTime.Today.AddYears(-30),
        CreditScore = creditScore,
        Loans = new List<Loan>()
    };
}