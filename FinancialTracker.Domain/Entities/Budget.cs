using FinancialTracker.Domain.Abstractions;

namespace FinancialTracker.Domain.Entities;

public class Budget : BaseEntity
{
    public string OwnerIdentityUserId { get; set; } = default!;
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = default!;

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";

    public DateTime PeriodStartUtc { get; set; }    // inclusive
    public DateTime PeriodEndUtc { get; set; }      // inclusive
}
