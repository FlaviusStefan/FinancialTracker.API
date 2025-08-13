using AutoMapper;
using FinancialTracker.Application.Transactions.Dto;
using FinancialTracker.Domain.Entities;

namespace FinancialTracker.Application.Transactions.Mapping;

public class TransactionProfile : Profile
{
    public TransactionProfile()
    {
        CreateMap<Transaction, TransactionDto>()
            .ForMember(d => d.Type, m => m.MapFrom(s => (int)s.Type));

        CreateMap<CreateTransactionRequest, Transaction>()
            .ForMember(d => d.Id, m => m.Ignore())
            .ForMember(d => d.TransferGroupId, m => m.Ignore())
            .ForMember(d => d.ReceiptUrl, m => m.Ignore())
            .ForMember(d => d.ReceiptFileName, m => m.Ignore());

        CreateMap<UpdateTransactionRequest, Transaction>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
