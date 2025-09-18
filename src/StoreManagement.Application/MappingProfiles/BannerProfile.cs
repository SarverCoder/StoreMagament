using AutoMapper;
using StoreManagement.Application.Models.Banners;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class BannerProfile : Profile    
{
    public BannerProfile()
    {
        CreateMap<Banner, BannerDto>().ReverseMap();
    }
}