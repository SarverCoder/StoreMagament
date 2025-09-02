using AutoMapper;
using StoreManagement.Application.Models.Users;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class UserProfile : Profile  
{
    public UserProfile()
    {
        CreateMap<User, UserDto>();
        CreateMap<UpdateUserDto, User>();
    }
}