using FinancialTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialTracker.Infrastructure.Persistence.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> b)
        {
            b.Property(p => p.Amount).HasColumnType("decimal(18,2)");
            b.Property(p => p.Currency).HasMaxLength(10).IsRequired();
            b.Property(p => p.Description).HasMaxLength(400);

            b.HasOne(p => p.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(p => p.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            b.HasIndex(p => new { p.OwnerIdentityUserId, p.DateUtc });
            b.HasIndex(p => p.TransferGroupId);
        }
    }
}
