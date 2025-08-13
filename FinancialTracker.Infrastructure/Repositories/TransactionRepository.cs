using FinancialTracker.Application.Abstractions.Repositories;
using FinancialTracker.Domain.Entities;
using FinancialTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinancialTracker.Infrastructure.Repositories;

public class TransactionRepository : GenericRepository<Transaction>, ITransactionRepository
{
    public TransactionRepository(AppDbContext db) : base(db) { }

    public async Task<decimal> GetAccountBalanceAsync(Guid accountId)
    {
        // Amount already carries sign (+ income, - expense)
        var sum = await _db.Transactions
            .Where(t => t.AccountId == accountId)
            .SumAsync(t => (decimal?)t.Amount) ?? 0m;

        return sum;
    }

    public async Task<IReadOnlyList<Transaction>> GetByOwnerAndDateRangeAsync(string ownerIdentityUserId, DateTime fromUtc, DateTime toUtc)
    {
        return await _db.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Where(t => t.OwnerIdentityUserId == ownerIdentityUserId &&
                        t.DateUtc >= fromUtc && t.DateUtc <= toUtc)
            .OrderByDescending(t => t.DateUtc)
            .AsNoTracking()
            .ToListAsync();
    }
}
