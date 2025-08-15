using AutoMapper;
using StoreManagement.Application.Models.Categories;
using StoreManagement.Domain.Entities;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        // CHILD mapping — MUHIM!
        CreateMap<CategoryCreateTranslationDto, CategoryTranslation>();
        CreateMap<CategoryUpdateTranslationDto, CategoryTranslation>();
        CreateMap<CategoryTranslation, CategoryGetTranslationDto>();

        // PARENT mapping
        CreateMap<CategoryCreateDto, Category>()
            .ForMember(d => d.Translations, o => o.MapFrom(s => s.Translations));

        CreateMap<CategoryUpdateDto, Category>()
            .ForMember(d => d.Translations, o => o.MapFrom(s => s.Translations))
            .ForMember(d => d.Id, o => o.Ignore());

        CreateMap<Category, CategoryGetDto>()
            .ForMember(d => d.CategoryId, o => o.MapFrom(s => s.Id));
    }
}
