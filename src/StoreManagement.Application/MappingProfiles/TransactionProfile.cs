using AutoMapper;
using StoreManagement.Application.Models.Transactions;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class TransactionProfile : Profile
{
    public TransactionProfile()
    {
        CreateMap<BalanceTransaction, TransactionDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(x => x.Status.ToString()));
    }
}