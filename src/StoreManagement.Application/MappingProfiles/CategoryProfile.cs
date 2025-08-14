using AutoMapper;
using StoreManagement.Application.Models.Categories;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        // Child
        CreateMap<Category, CategoryGetDto>();

        // GET: Entity -> DTO
        CreateMap<CategoryCreateDto, Category>();

        // CREATE: DTO -> Entity
        CreateMap<CategoryUpdateDto, Category>();

    }
}