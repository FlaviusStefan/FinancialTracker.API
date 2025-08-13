using FinancialTracker.Application.Transactions.Dto;

namespace FinancialTracker.Application.Abstractions.Services;

public interface ITransactionService
{
    Task<TransactionDto> CreateAsync(CreateTransactionRequest request);
    Task<TransactionDto?> GetAsync(Guid id);
    Task<IReadOnlyList<TransactionDto>> ListAsync(string ownerId, DateTime fromUtc, DateTime toUtc, int skip = 0, int take = 50);
    Task<TransactionDto> UpdateAsync(UpdateTransactionRequest request);
    Task DeleteAsync(Guid id);
}
