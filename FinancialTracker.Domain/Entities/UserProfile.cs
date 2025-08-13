using FinancialTracker.Domain.Abstractions;

namespace FinancialTracker.Domain.Entities;

public class UserProfile : BaseEntity
{
    // Links to ASP.NET Identity user by Id string (Guid string)
    public string IdentityUserId { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? FullName { get; set; }

    // Future-proof: user-level settings like currency, locale
    public string DefaultCurrency { get; set; } = "USD";
}
