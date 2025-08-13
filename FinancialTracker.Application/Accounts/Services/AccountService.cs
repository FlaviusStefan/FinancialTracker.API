using AutoMapper;
using FinancialTracker.Application.Abstractions.Repositories;
using FinancialTracker.Application.Abstractions.Services;
using FinancialTracker.Application.Accounts.Dto;
using FinancialTracker.Domain.Entities;
using FluentValidation;

namespace FinancialTracker.Application.Accounts.Services;

public class AccountService : IAccountService
{
    private readonly IGenericRepository<Account> _accounts;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateAccountRequest> _createValidator;

    public AccountService(
        IGenericRepository<Account> accounts,
        IUnitOfWork uow,
        IMapper mapper,
        IValidator<CreateAccountRequest> createValidator)
    {
        _accounts = accounts;
        _uow = uow;
        _mapper = mapper;
        _createValidator = createValidator;
    }

    public async Task<AccountDto?> GetAsync(Guid id)
    {
        var acc = await _accounts.GetByIdAsync(id);
        return acc is null ? null : _mapper.Map<AccountDto>(acc);
    }

    public async Task<IReadOnlyList<AccountDto>> ListAsync(string ownerId, int skip = 0, int take = 50)
    {
        var list = await _accounts.ListAsync(
            predicate: a => a.OwnerIdentityUserId == ownerId,
            orderBy: q => q.OrderBy(a => a.Name),
            includes: null,
            skip: skip,
            take: take);

        return list.Select(_mapper.Map<AccountDto>).ToList();
    }

    public async Task<AccountDto> CreateAsync(CreateAccountRequest request)
    {
        await _createValidator.ValidateAndThrowAsync(request);

        // unique name per owner guard (optional)
        var exists = await _accounts.AnyAsync(a =>
            a.OwnerIdentityUserId == request.OwnerIdentityUserId && a.Name == request.Name);
        if (exists) throw new InvalidOperationException("An account with this name already exists.");

        var entity = _mapper.Map<Account>(request);
        await _accounts.AddAsync(entity);
        await _uow.SaveChangesAsync();

        return _mapper.Map<AccountDto>(entity);
    }

    public async Task<AccountDto> UpdateAsync(UpdateAccountRequest request)
    {
        var existing = await _accounts.GetByIdAsync(request.Id) ??
                       throw new KeyNotFoundException("Account not found");

        if (request.Name is not null) existing.Name = request.Name;
        if (request.Currency is not null) existing.Currency = request.Currency;

        _accounts.Update(existing);
        await _uow.SaveChangesAsync();

        return _mapper.Map<AccountDto>(existing);
    }

    public async Task DeleteAsync(Guid id)
    {
        var existing = await _accounts.GetByIdAsync(id) ??
                       throw new KeyNotFoundException("Account not found");

        // Optional safety: prevent delete if it has transactions. Uncomment if desired:
        // if (existing.Transactions.Any()) throw new InvalidOperationException("Account has transactions.");

        _accounts.Remove(existing); // soft-delete will kick in
        await _uow.SaveChangesAsync();
    }
}
