using AutoMapper;
using StoreManagement.Application.Models.DemoRequests;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class DemoRequestProfile : Profile
{
    public DemoRequestProfile()
    {
        CreateMap<DemoRequest, DemoRequestDto>();
    }
    
}