using FinancialTracker.Domain.Abstractions;
using FinancialTracker.Domain.Enums;

namespace FinancialTracker.Domain.Entities;

public class Transaction : BaseEntity
{
    public string OwnerIdentityUserId { get; set; } = default!;

    public Guid AccountId { get; set; }
    public Account Account { get; set; } = default!;

    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }

    public TransactionType Type { get; set; }
    public DateTime DateUtc { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";

    public string? Description { get; set; }

    // For transfers: link the pair (out/in) together
    public Guid? TransferGroupId { get; set; }

    // Receipt file (stored via blob/local path; we’ll implement infra later)
    public string? ReceiptUrl { get; set; }
    public string? ReceiptFileName { get; set; }
}
