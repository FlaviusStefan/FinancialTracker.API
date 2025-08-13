namespace FinancialTracker.Application.Transactions.Dto;

public record TransactionDto(
    Guid Id,
    string OwnerIdentityUserId,
    Guid AccountId,
    Guid? CategoryId,
    int Type,
    DateTime DateUtc,
    decimal Amount,
    string Currency,
    string? Description,
    Guid? TransferGroupId,
    string? ReceiptUrl,
    string? ReceiptFileName
);

public record CreateTransactionRequest(
    string OwnerIdentityUserId,
    Guid AccountId,
    Guid? CategoryId,
    int Type,
    DateTime DateUtc,
    decimal Amount,
    string Currency,
    string? Description
);

public record UpdateTransactionRequest(
    Guid Id,
    Guid? CategoryId,
    DateTime? DateUtc,
    decimal? Amount,
    string? Description
);
