namespace LoanManagement.Application.DTOs.Customer;

public class CreateCustomerDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PersonalNumber { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public int CreditScore { get; set; }
}
