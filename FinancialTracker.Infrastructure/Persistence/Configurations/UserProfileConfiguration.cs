using FinancialTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialTracker.Infrastructure.Persistence.Configurations
{
    public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> b)
        {
            b.Property(p => p.Email).HasMaxLength(256).IsRequired();
            b.Property(p => p.DefaultCurrency).HasMaxLength(10).IsRequired();
            b.HasIndex(p => p.IdentityUserId).IsUnique();
            b.HasIndex(p => p.Email).IsUnique();
        }
    }
}
