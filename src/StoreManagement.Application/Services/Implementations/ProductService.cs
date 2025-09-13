using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models.Products;
using StoreManagement.Application.Models.Products.ProductTranslations;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;
using System.Text.Json;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Products.ProductFeatures;


namespace StoreManagement.Application.Services.Implementations;

public class ProductService : IProductService
{
    private readonly DatabaseContext _context;
    private readonly IImageService _imageService;
    private readonly IMapper _mapper;


    public ProductService(
        DatabaseContext context, 
        IImageService imageService,
        IMapper mapper)
    {
        _context = context;
        _imageService = imageService;
        _mapper = mapper;
    }

    public async Task<ProductGetDto> CreateAsync(ProductCreateDto productDto)
    {
        var translationsDto = JsonSerializer.Deserialize<List<ProductTranslationRequestDto>>(productDto.Translations,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        var featuresDto = JsonSerializer.Deserialize<List<ProductFeatureRequestDto>>(productDto.Features,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (translationsDto == null || !translationsDto.Any())
            throw new ValidationException("Translations data is required.");


        var translations = _mapper.Map<List<ProductTranslation>>(translationsDto);
        var features = _mapper.Map<List<ProductFeature>>(featuresDto);


        var product = new Product
        {
            Width = productDto.Width,
            Height = productDto.Height,
            Length = productDto.Length,
            CollectionPrice = productDto.CollectionPrice,
            ProductCount = productDto.ProductCount,
            SellPrice = productDto.SellPrice,
            NaturalPrice = productDto.NaturalPrice,
            ProductBrandName = productDto.ProductBrandName,
            Situation = productDto.Situation,
            StoreId = productDto.StoreId,
            Guarantee = productDto.Guarantee,
            Translations = translations,
            ProductFeatures = features,
            Images = new List<Image>()
        };
        // Unikallikni tekshirish
        foreach (var translation in product.Translations)
        {
            var exists = await _context.Products
                .Include(p => p.Translations)
                .FirstOrDefaultAsync(p =>
                        p.Translations.Any(t =>
                            t.Language == translation.Language &&
                            t.ProductName == translation.ProductName &&
                            t.CategoryName == translation.CategoryName)
                   );

            if (exists != null)
                throw new ValidationException($"Product with name '{translation.ProductName}' already exists in language '{translation.Language}'.");
        }

        // Images upload
        if (productDto.Images != null && productDto.Images.Any())
        {
            foreach (var imageDto in productDto.Images)
            {
                var uploadedImage = await _imageService.UploadImageAsync(imageDto);
                product.Images.Add(uploadedImage);
            }
        }

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        return _mapper.Map<ProductGetDto>(product);


    }

    public async Task<ProductGetDto> GetByIdAsync(long id, string language)
    {
        Product? product;

        if (string.IsNullOrWhiteSpace(language))
        {
            product = await _context.Products
                .Where(p => p.Id == id)
                .Include(p => p.Images)
                .Include(p => p.Translations)
                .Include(x => x.ProductFeatures)
                .AsSplitQuery()
                .FirstOrDefaultAsync();
        }
        else
        {
            product = await _context.Products
                .Where(p => p.Id == id && p.Translations.Any(t => t.Language == language) || p.ProductFeatures.Any(t => t.Language == language))
                .Include(p => p.Translations)
                .Include(p => p.Images)
                .Include(x => x.ProductFeatures)
                .AsSplitQuery()
                .FirstOrDefaultAsync();
        }

        if (product == null)
            throw new NotFoundException($"Product not found {id}");

        var productDto = _mapper.Map<ProductGetDto>(product);

        if (!string.IsNullOrWhiteSpace(language))
        {
            productDto.Translations = productDto.Translations
                .Where(t => t.Language == language)
                .ToList();
        }

        return productDto;
    }

    public async Task<IEnumerable<ProductGetDto>> GetAllAsync(long storeId, string language)
    {
        IEnumerable<Product> products;

        if (string.IsNullOrWhiteSpace(language))
        {
             products = await _context.Products
                .Where(p => p.StoreId == storeId)
                .Include(p => p.Images)
                .Include(p => p.Translations)
                .Include(x => x.ProductFeatures)
                .AsSplitQuery()
                .ToListAsync();
        }
        else
        {
            products = await _context.Products
                 .Where(p => p.StoreId == storeId && p.Translations.Any(t => t.Language == language) || p.ProductFeatures.Any(t => t.Language == language))
                 .Include(p => p.Translations)
                 .Include(p => p.Images)
                 .Include(x => x.ProductFeatures)
                 .AsSplitQuery()
                 .ToListAsync();
        }

        var productDtos = _mapper.Map<List<ProductGetDto>>(products);

        if (!string.IsNullOrWhiteSpace(language))
        {
            foreach (var prod in productDtos)
            {
                prod.Translations = prod.Translations
                    .Where(t => t.Language == language)
                    .ToList();
            }
        }

        return productDtos;
    }

    public async Task<ProductGetDto> UpdateAsync(long id, ProductUpdateDto productDto)
    {
        var existingProduct = await _context.Products
        .Include(p => p.Images)
        .Include(p => p.Translations)
        .Include(x => x.ProductFeatures)
        .FirstOrDefaultAsync(p => p.Id == id);

        if (existingProduct == null)
            throw new NotFoundException( "Product not found.");

        var translationsDto = JsonSerializer.Deserialize<List<ProductTranslationRequestDto>>(productDto.Translations,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (translationsDto == null || !translationsDto.Any())
            throw new ValidationException("Translations data is required.");

        var featuresDto = JsonSerializer.Deserialize<List<ProductFeatureRequestDto>>(productDto.Features,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        // Unikallikni tekshirish
        foreach (var translation in translationsDto)
        {
            var duplicate = await _context.Products
                .AnyAsync(p =>
                    p.Id != id &&
                    p.Translations.Any(t =>
                        t.Language == translation.Language &&
                        t.ProductName.ToLower() == translation.ProductName.ToLower()));

            if (duplicate)
                throw new ValidationException($"Another product with name '{translation.ProductName}' already exists in language '{translation.Language}'.");
        }

        // Oddiy maydonlarni update qilish (AutoMapper bilan)
        _mapper.Map(productDto, existingProduct);

        // Translations boshqarish: delete, update, add
        var dtoTranslationIds = translationsDto
            .Where(t => t.Id != null && t.Id != 0)
            .Select(t => t.Id!.Value)
            .ToList();

        // O'chirilgan tarjimalarni aniqlash
        var translationsToRemove = existingProduct.Translations
            .Where(t => !dtoTranslationIds.Contains(t.Id))
            .ToList();

        _context.ProductTranslations.RemoveRange(translationsToRemove);

        // Qo'shish va yangilash
        foreach (var dtoTranslation in translationsDto)
        {
            if (dtoTranslation.Id == null || dtoTranslation.Id == 0)
            {
                var newTranslation = new ProductTranslation
                {
                    Language = dtoTranslation.Language,
                    ProductName = dtoTranslation.ProductName,
                    ProductDescription = dtoTranslation.ProductDescription,
                    CategoryName = dtoTranslation.CategoryName,
                    Material = dtoTranslation.Material
                };
                existingProduct.Translations.Add(newTranslation);
            }
            else
            {
                var existingTranslation = existingProduct.Translations.FirstOrDefault(t => t.Id == dtoTranslation.Id);
                if (existingTranslation != null)
                {
                    existingTranslation.Language = dtoTranslation.Language;
                    existingTranslation.ProductName = dtoTranslation.ProductName;
                    existingTranslation.ProductDescription = dtoTranslation.ProductDescription;
                    existingTranslation.CategoryName = dtoTranslation.CategoryName;
                    existingTranslation.Material = dtoTranslation.Material;
                }
                else
                {
                    var newTranslation = new ProductTranslation
                    {
                        Language = dtoTranslation.Language,
                        ProductName = dtoTranslation.ProductName,
                        ProductDescription = dtoTranslation.ProductDescription,
                        CategoryName = dtoTranslation.CategoryName,
                        Material = dtoTranslation.Material

                    };
                    existingProduct.Translations.Add(newTranslation);
                }
            }
        }

        // ✅ ProductFeatures boshqarish (xuddi Translations kabi)
        var dtoFeatureIds = featuresDto
            .Where(f => f.Id != null && f.Id != 0)
            .Select(f => f.Id!.Value)
            .ToList();

        var featuresToRemove = existingProduct.ProductFeatures
            .Where(f => !dtoFeatureIds.Contains(f.Id))
            .ToList();

        _context.ProductFeatures.RemoveRange(featuresToRemove);

        foreach (var dtoFeature in featuresDto)
        {
            if (dtoFeature.Id == null || dtoFeature.Id == 0)
            {
                var newFeature = new ProductFeature
                {
                    Language = dtoFeature.Language,
                    Feature = dtoFeature.Feature
                };
                existingProduct.ProductFeatures.Add(newFeature);
            }
            else
            {
                var existingFeature = existingProduct.ProductFeatures.FirstOrDefault(f => f.Id == dtoFeature.Id);
                if (existingFeature != null)
                {
                    existingFeature.Language = dtoFeature.Language;
                    existingFeature.Feature = dtoFeature.Feature;
                }
            }
        }

        // Images qo‘shish
        if (productDto.Images != null && productDto.Images.Any())
        {
            foreach (var imageDto in productDto.Images)
            {
                var uploadedImage = await _imageService.UploadImageAsync(imageDto);
                existingProduct.Images.Add(uploadedImage);
            }
        }

        _context.Products.Update(existingProduct);
        var changes = await _context.SaveChangesAsync();

        if (changes == 0)
            throw new InternalServerErrorException( "Failed to update product.");

        return _mapper.Map<ProductGetDto>(existingProduct);
    }

    public async Task<ApiResult<string>> DeleteAsync(long id)
    {
        var existingProduct = await _context.Products
            .Include(p => p.Images)
            .Include(p => p.Translations)
            .Include(x => x.ProductFeatures)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (existingProduct == null)
            throw new NotFoundException("Product not found.");

        // Images ni o‘chirish (agar fayllar serverda bo‘lsa, xizmati orqali o‘chirish mumkin)
        if (existingProduct.Images != null && existingProduct.Images.Any())
        {
            foreach (var image in existingProduct.Images.ToList())
            {
                await _imageService.DeleteImageAsync(image.Id); // storage dan o‘chirish
               
            }
        }

        // Translations ni o‘chirish
        if (existingProduct.Translations != null && existingProduct.Translations.Any())
        {
            _context.ProductTranslations.RemoveRange(existingProduct.Translations);
        }

        // Features ni ochirish 
        if (existingProduct.ProductFeatures != null && existingProduct.ProductFeatures.Any())
        {
            _context.ProductFeatures.RemoveRange(existingProduct.ProductFeatures);
        }

        // Product ni o‘chirish
        _context.Products.Remove(existingProduct);

        var changes = await _context.SaveChangesAsync();
        return ApiResult<string>.Success("Product successfully deleted");
    }
}