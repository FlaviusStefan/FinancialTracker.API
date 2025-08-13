using FinancialTracker.Application.Accounts.Dto;

namespace FinancialTracker.Application.Abstractions.Services;

public interface IAccountService
{
    Task<AccountDto?> GetAsync(Guid id);
    Task<IReadOnlyList<AccountDto>> ListAsync(string ownerId, int skip = 0, int take = 50);
    Task<AccountDto> CreateAsync(CreateAccountRequest request);
    Task<AccountDto> UpdateAsync(UpdateAccountRequest request);
    Task DeleteAsync(Guid id);
}
