using FinancialTracker.Domain.Entities;

namespace FinancialTracker.Application.Abstractions.Repositories;

public interface ITransactionRepository : IGenericRepository<Transaction>
{
    Task<decimal> GetAccountBalanceAsync(Guid accountId);
    Task<IReadOnlyList<Transaction>> GetByOwnerAndDateRangeAsync(string ownerIdentityUserId, DateTime fromUtc, DateTime toUtc);
}
