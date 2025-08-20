using StoreManagement.Application.Models.Images;
using StoreManagement.Application.Models.Products.ProductTranslations;

namespace StoreManagement.Application.Models.Products;

public class ProductGetDto
{
    public long Id { get; set; }
    public string ProductSize { get; set; }
    public long ProductCount { get; set; }
    public decimal SellPrice { get; set; } = 0;
    public decimal NaturalPrice { get; set; } = 0;
    public string ProductBrandName { get; set; } = string.Empty;
    public bool Situation { get; set; } = false;
    public long StoreId { get; set; }

    public List<ProductTranslationResponseDto> Translations { get; set; } = new();
    public List<ImageGetDto> Images { get; set; } = new();
}

