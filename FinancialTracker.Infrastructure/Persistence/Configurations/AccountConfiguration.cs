using FinancialTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialTracker.Infrastructure.Persistence.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> b)
        {
            b.Property(p => p.Name).HasMaxLength(100).IsRequired();
            b.Property(p => p.Currency).HasMaxLength(10).IsRequired();
            b.Property(p => p.InitialBalance).HasColumnType("decimal(18,2)");
            b.Property(p => p.CurrentBalance).HasColumnType("decimal(18,2)");
            b.HasIndex(p => new { p.OwnerIdentityUserId, p.Name }).IsUnique();
        }
    }
}
