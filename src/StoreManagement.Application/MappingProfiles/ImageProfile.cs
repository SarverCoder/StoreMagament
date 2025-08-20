using AutoMapper;
using StoreManagement.Application.Models.Images;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class ImageProfile : Profile
{
    public ImageProfile()
    {
        CreateMap<Image, ImageGetDto>();
    }
}