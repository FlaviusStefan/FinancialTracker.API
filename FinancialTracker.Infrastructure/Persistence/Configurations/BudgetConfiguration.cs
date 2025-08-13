using FinancialTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialTracker.Infrastructure.Persistence.Configurations
{
    public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
    {
        public void Configure(EntityTypeBuilder<Budget> b)
        {
            b.Property(p => p.Amount).HasColumnType("decimal(18,2)");
            b.Property(p => p.Currency).HasMaxLength(10).IsRequired();

            b.HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(p => new { p.OwnerIdentityUserId, p.CategoryId, p.PeriodStartUtc, p.PeriodEndUtc }).IsUnique();
        }
    }
}
