using AutoMapper;
using StoreManagement.Application.Models.Stories;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class StoreProfile : Profile
{
    public StoreProfile()
    {
        CreateMap<StoreCreateDto, Store>();

        CreateMap<StoreUpdateDto, Store>()
            .ForAllMembers(opt =>
                opt.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<Store, StoreGetDto>();
       
    }
}