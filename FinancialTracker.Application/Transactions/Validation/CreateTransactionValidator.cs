using FinancialTracker.Application.Transactions.Dto;
using FluentValidation;

namespace FinancialTracker.Application.Transactions.Validation;

public class CreateTransactionValidator : AbstractValidator<CreateTransactionRequest>
{
    public CreateTransactionValidator()
    {
        RuleFor(x => x.OwnerIdentityUserId).NotEmpty();
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.Type).InclusiveBetween(0, 3); 
        RuleFor(x => x.DateUtc).LessThanOrEqualTo(DateTime.UtcNow.AddMinutes(5));
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Amount).NotEqual(0m);
    }
}
