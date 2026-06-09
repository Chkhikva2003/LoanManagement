using FluentValidation;
using LoanManagement.Application.Interfaces;
using LoanManagement.Application.Services;
using LoanManagement.Application.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace LoanManagement.Application;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ILoanService, LoanService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddValidatorsFromAssemblyContaining<CreateCustomerValidator>();
        //services.AddValidatorsFromAssemblyContaining<CreateLoanApplicationValidator>();
        //services.AddValidatorsFromAssemblyContaining<CreatePaymentValidator>();
        //services.AddValidatorsFromAssemblyContaining<LoginValidator>();
        //services.AddValidatorsFromAssemblyContaining<RegisterValidator>();

        return services;
    }
}
