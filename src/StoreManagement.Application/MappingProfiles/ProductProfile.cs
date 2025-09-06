using AutoMapper;
using StoreManagement.Application.Models.Products;
using StoreManagement.Application.Models.Products.ProductFeatures;
using StoreManagement.Application.Models.Products.ProductTranslations;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<ProductCreateDto, Product>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore()) // IFormFile uchun upload xizmat qiladi, map qilinmaydi
            .ForMember(dest => dest.ProductFeatures, opt => opt.Ignore());

        CreateMap<Product, ProductGetDto>()
            .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images))
            .ForMember(dest => dest.Features, opt => opt.MapFrom(src => src.ProductFeatures));

        // DTO -> Entity
        CreateMap<ProductUpdateDto, Product>()
            .ForMember(dest => dest.Images, opt => opt.Ignore()) // Imagesni alohida handle qilyapsan
            .ForMember(dest => dest.Translations, opt => opt.Ignore()) // Translationsni ham alohida boshqarasan
            .ForMember(dest => dest.ProductFeatures, opt => opt.Ignore());

        CreateMap<ProductTranslationRequestDto, ProductTranslation>().ReverseMap();
        CreateMap<ProductTranslation, ProductTranslationResponseDto>().ReverseMap();

        CreateMap<ProductFeatureRequestDto, ProductFeature>().ReverseMap();
        CreateMap<ProductFeature, ProductFeatureResponseDto>().ReverseMap();
    }

}