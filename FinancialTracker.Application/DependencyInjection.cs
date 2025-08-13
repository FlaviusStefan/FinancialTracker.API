using FinancialTracker.Application.Abstractions.Services;
using FinancialTracker.Application.Accounts.Services;
using FinancialTracker.Application.Transactions.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace FinancialTracker.Application;  // <-- IMPORTANT

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Services
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransactionService, TransactionService>(); // (you already have this)

        return services;
    }
}
