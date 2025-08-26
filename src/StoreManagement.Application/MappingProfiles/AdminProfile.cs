using AutoMapper;
using StoreManagement.Application.Models.Admins;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class AdminProfile : Profile
{
    public AdminProfile()
    {
        CreateMap<Admin, AdminDto>()
            .ForMember(dest => dest.CountStore, src => src.MapFrom(s => s.Stores.Count()));
        CreateMap<UpdateAdminDto, Admin>();
    }
}