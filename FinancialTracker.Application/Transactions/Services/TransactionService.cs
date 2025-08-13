using AutoMapper;
using FinancialTracker.Application.Abstractions.Repositories;
using FinancialTracker.Application.Abstractions.Services;
using FinancialTracker.Application.Transactions.Dto;
using FinancialTracker.Domain.Entities;
using FinancialTracker.Domain.Enums;
using FluentValidation;

namespace FinancialTracker.Application.Transactions.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repo;
    private readonly IGenericRepository<Account> _accounts;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateTransactionRequest> _createValidator;

    public TransactionService(
        ITransactionRepository repo,
        IGenericRepository<Account> accounts,
        IUnitOfWork uow,
        IMapper mapper,
        IValidator<CreateTransactionRequest> createValidator)
    {
        _repo = repo;
        _accounts = accounts;
        _uow = uow;
        _mapper = mapper;
        _createValidator = createValidator;
    }

    public async Task<TransactionDto> CreateAsync(CreateTransactionRequest request)
    {
        await _createValidator.ValidateAndThrowAsync(request);

        var account = await _accounts.GetByIdAsync(request.AccountId)
                      ?? throw new KeyNotFoundException("Account not found");

        var entity = _mapper.Map<Transaction>(request);
        entity.Type = (TransactionType)request.Type;

        await _repo.AddAsync(entity);
        account.CurrentBalance += request.Amount;
        _accounts.Update(account);

        await _uow.SaveChangesAsync();
        return _mapper.Map<TransactionDto>(entity);
    }

    public async Task<TransactionDto?> GetAsync(Guid id)
    {
        var item = await _repo.GetByIdAsync(id);
        return item is null ? null : _mapper.Map<TransactionDto>(item);
    }

    public async Task<IReadOnlyList<TransactionDto>> ListAsync(string ownerId, DateTime fromUtc, DateTime toUtc, int skip = 0, int take = 50)
    {
        var items = await _repo.GetByOwnerAndDateRangeAsync(ownerId, fromUtc, toUtc);
        var page = items.Skip(skip).Take(take).ToList();
        return page.Select(_mapper.Map<TransactionDto>).ToList();
    }

    public async Task<TransactionDto> UpdateAsync(UpdateTransactionRequest request)
    {
        var existing = await _repo.GetByIdAsync(request.Id) ?? throw new KeyNotFoundException("Transaction not found");
        var oldAmount = existing.Amount;

        if (request.CategoryId.HasValue) existing.CategoryId = request.CategoryId;
        if (request.DateUtc.HasValue) existing.DateUtc = request.DateUtc.Value;
        if (request.Amount.HasValue) existing.Amount = request.Amount.Value;
        if (request.Description is not null) existing.Description = request.Description;

        _repo.Update(existing);

        if (request.Amount.HasValue && request.Amount.Value != oldAmount)
        {
            var account = await _accounts.GetByIdAsync(existing.AccountId) ?? throw new KeyNotFoundException("Account not found");
            account.CurrentBalance += (existing.Amount - oldAmount);
            _accounts.Update(account);
        }

        await _uow.SaveChangesAsync();
        return _mapper.Map<TransactionDto>(existing);
    }

    public async Task DeleteAsync(Guid id)
    {
        var existing = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Transaction not found");
        var account = await _accounts.GetByIdAsync(existing.AccountId) ?? throw new KeyNotFoundException("Account not found");
        account.CurrentBalance -= existing.Amount;
        _accounts.Update(account);

        _repo.Remove(existing);
        await _uow.SaveChangesAsync();
    }
}
