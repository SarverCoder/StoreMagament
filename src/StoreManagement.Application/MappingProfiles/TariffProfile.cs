using AutoMapper;
using StoreManagement.Application.Models.Tariffs;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class TariffProfile : Profile
{
    public TariffProfile()
    {
        CreateMap<CreateTariffDto, Tariff>();
        CreateMap<Tariff, TariffDto>()
            .ForMember(dest => dest.BuyCount, opt => opt.MapFrom(x => x.StoreTariffs.Count()));
        CreateMap<UpdateTariffDto, Tariff>();

        CreateMap<StoreTariff, CurrentTariffDto>();
        CreateMap<StoreTariff, TariffHistoryDto>();
    }
}