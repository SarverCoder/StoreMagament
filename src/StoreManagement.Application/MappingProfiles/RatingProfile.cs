using AutoMapper;
using StoreManagement.Application.Models.Ratings;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class RatingProfile : Profile
{
    public RatingProfile()
    {
        CreateMap<ProductRating, ProductRatingGetDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(x => x.User.FullName));


    }
}