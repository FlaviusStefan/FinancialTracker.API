using FinancialTracker.Domain.Abstractions;

namespace FinancialTracker.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = default!;
    public string OwnerIdentityUserId { get; set; } = default!;

    public Guid? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }
    public ICollection<Category> Children { get; set; } = new List<Category>();
}
