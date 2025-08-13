using FinancialTracker.Domain.Abstractions;
using System.Transactions;

namespace FinancialTracker.Domain.Entities;

public class Account : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Currency { get; set; } = "USD";
    public decimal InitialBalance { get; set; }
    public decimal CurrentBalance { get; set; }

    // Owner
    public string OwnerIdentityUserId { get; set; } = default!;

    // Navigation
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
