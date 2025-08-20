using AutoMapper;
using StoreManagement.Application.Models.Products;
using StoreManagement.Application.Models.Products.ProductTranslations;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<ProductCreateDto, Product>()
            .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
            .ForMember(dest => dest.Images, opt => opt.Ignore()); // IFormFile uchun upload xizmat qiladi, map qilinmaydi

        CreateMap<Product, ProductGetDto>()
            .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images));

        CreateMap<ProductTranslationRequestDto, ProductTranslation>().ReverseMap();
        CreateMap<ProductTranslation, ProductTranslationResponseDto>().ReverseMap();
    }

}