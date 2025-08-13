using FinancialTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialTracker.Infrastructure.Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> b)
        {
            b.Property(p => p.Name).HasMaxLength(100).IsRequired();
            b.HasOne(p => p.ParentCategory)
                .WithMany(p => p.Children)
                .HasForeignKey(p => p.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(p => new { p.OwnerIdentityUserId, p.Name }).IsUnique();
        }
    }
}
