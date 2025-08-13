using AutoMapper;
using FinancialTracker.Application.Accounts.Dto;
using FinancialTracker.Domain.Entities;

namespace FinancialTracker.Application.Accounts.Mapping;

public class AccountProfile : Profile
{
    public AccountProfile()
    {
        CreateMap<Account, AccountDto>();
        CreateMap<CreateAccountRequest, Account>()
            .ForMember(d => d.Id, m => m.Ignore())
            .ForMember(d => d.CurrentBalance, m => m.MapFrom(s => s.InitialBalance));
    }
}
