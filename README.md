# Loan Management System

A clean CQRS-free REST API built with **ASP.NET Core 8** and **Clean Architecture** for managing customers, loans, and payments — without MediatR.

## Architecture

- **Clean Architecture**: Domain → Application → Infrastructure → API
- **Repository Pattern + Unit of Work**: Abstracts all data access
- **JWT Authentication**: BCrypt password hashing, HS256 tokens
- **Soft Delete**: Global EF Core query filters on all entities
- **SQL Server**: Windows Authentication connection string

## Project Structure

```
LoanManagement/
├── LoanManagement.Domain/
│   ├── Entities/
│   │   ├── BaseEntity.cs
│   │   ├── Customer.cs
│   │   ├── Loan.cs
│   │   ├── Payment.cs
│   │   ├── LoanSchedule.cs
│   │   └── AppUser.cs
│   └── Enums/
│       └── LoanStatus.cs
├── LoanManagement.Application/
│   ├── DTOs/
│   │   ├── Auth/        AuthDtos.cs
│   │   ├── Customer/    CustomerDtos.cs
│   │   ├── Loan/        LoanDtos.cs
│   │   └── Payment/     PaymentDtos.cs
│   ├── Interfaces/
│   │   ├── IRepositories.cs
│   │   ├── IServices.cs
│   │   └── IJwtTokenService.cs
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── CustomerService.cs
│   │   ├── LoanService.cs
│   │   └── PaymentService.cs
│   ├── Validators/
│   │   └── Validators.cs
│   └── ApplicationServiceExtensions.cs
├── LoanManagement.Infrastructure/
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Repositories/
│   │   ├── BaseRepository.cs
│   │   └── Repositories.cs
│   ├── Services/
│   │   └── JwtTokenService.cs
│   ├── UnitOfWork.cs
│   └── InfrastructureServiceExtensions.cs
├── LoanManagement.API/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CustomersController.cs
│   │   ├── LoansController.cs
│   │   └── PaymentsController.cs
│   ├── Middleware/
│   │   └── ExceptionHandlingMiddleware.cs
│   ├── Extensions/
│   │   └── SwaggerExtensions.cs
│   ├── Program.cs
│   └── appsettings.json
└── LoanManagement.Tests/
    ├── LoanServiceTests.cs
    ├── PaymentServiceTests.cs
    └── ValidatorTests.cs
```

## Setup

### Prerequisites
- .NET 8 SDK
- SQL Server (local or Express)

### Steps

1. **Update connection string** in `LoanManagement.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=LoanManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
> Change `Server=.` to your instance name if needed, e.g. `Server=.\SQLEXPRESS`

2. **Apply migrations**:
```bash
dotnet ef migrations add InitialCreate \
  --project LoanManagement.Infrastructure \
  --startup-project LoanManagement.API

dotnet ef database update \
  --project LoanManagement.Infrastructure \
  --startup-project LoanManagement.API
```

3. **Run the application**:
```bash
dotnet run --project LoanManagement.API
```

4. **Open Swagger**:

Navigate to `https://localhost:{port}/`

## Authentication

All endpoints except `/api/auth/register` and `/api/auth/login` require a Bearer token.

### Register
```bash
curl -X POST https://localhost:{port}/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"secret123"}'
```

### Login
```bash
curl -X POST https://localhost:{port}/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"secret123"}'
```

Copy the returned `token` and click **Authorize** in Swagger UI.

## API Endpoints

### Auth
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Login and get JWT token |

### Customers
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/customers` | Create a customer |
| GET | `/api/customers/{id}` | Get customer by ID |
| GET | `/api/customers/loans?customerId={id}` | Get all loans for a customer |

### Loans
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/loans/CreateApplication` | Submit a loan application |
| GET | `/api/loans/{id}` | Get loan status and schedule |

### Payments
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/payments` | Make a payment on a loan |

## Key Concepts

### Loan Approval Logic
- Customer must be at least 18 years old
- `CreditScore < 300` → Rejected
- `CreditScore >= 300` → Approved, payment schedule is generated automatically

### Interest Rate Tiers
| Credit Score | Rate |
|---|---|
| 700+ | 8% |
| 500–699 | 12% |
| 300–499 | 18% |
| Below 300 | Rejected |

### Monthly Payment Formula (PMT)
```
PMT = P × [r(1+r)^n] / [(1+r)^n − 1]

  P = principal
  r = monthly rate (annual rate / 12 / 100)
  n = term in months
```

### Payment Processing
- Payment is recorded in the `Payments` table
- The next unpaid `LoanSchedule` entry is marked as paid
- When all entries are paid, loan `Status` → `Closed`
- Payments on Closed, Rejected, or Pending loans return `400`

## Testing

```bash
dotnet test LoanManagement.Tests
```

Covers: loan approval logic, payment flow, and all FluentValidation boundary cases.

## NuGet Packages

### LoanManagement.Application
```bash
dotnet add package FluentValidation --version 11.9.0
dotnet add package FluentValidation.DependencyInjectionExtensions --version 11.9.0
dotnet add package Microsoft.Extensions.DependencyInjection.Abstractions --version 8.0.0
dotnet add package BCrypt.Net-Next --version 4.0.3
```

### LoanManagement.Infrastructure
```bash
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.0
dotnet add package System.IdentityModel.Tokens.Jwt --version 7.3.1
dotnet add package BCrypt.Net-Next --version 4.0.3
```

### LoanManagement.API
```bash
dotnet add package Swashbuckle.AspNetCore --version 6.6.2
dotnet add package Microsoft.AspNetCore.OpenApi --version 8.0.0
dotnet add package FluentValidation.AspNetCore --version 11.3.0
```

### LoanManagement.Tests
```bash
dotnet add package xunit --version 2.7.0
dotnet add package xunit.runner.visualstudio --version 2.5.7
dotnet add package Microsoft.NET.Test.Sdk --version 17.9.0
dotnet add package Moq --version 4.20.70
dotnet add package FluentAssertions --version 6.12.0
```
