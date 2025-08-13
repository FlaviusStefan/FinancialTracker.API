namespace FinancialTracker.Application.Accounts.Dto;

public record AccountDto(
    Guid Id,
    string OwnerIdentityUserId,
    string Name,
    string Currency,
    decimal InitialBalance,
    decimal CurrentBalance
);

public record CreateAccountRequest(
    string OwnerIdentityUserId,
    string Name,
    string Currency,
    decimal InitialBalance
);

public record UpdateAccountRequest(
    Guid Id,
    string? Name,
    string? Currency
);
