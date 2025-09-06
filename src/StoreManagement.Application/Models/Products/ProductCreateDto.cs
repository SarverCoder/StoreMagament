using Microsoft.AspNetCore.Http;

namespace StoreManagement.Application.Models.Products;

public class ProductCreateDto
{
    public string? Translations { get; set; }
    public string? Features { get; set; }
    public string? Sku { get; set; }
    public bool? IsDiscount { get; set; }
    public decimal? NewPrice { get; set; }
    public string? Width { get; set; }
    public string? Height { get; set; }
    public string? Length { get; set; }
    public decimal CollectionPrice { get; set; }
    public long ProductCount { get; set; }
    public decimal SellPrice { get; set; } = 0;
    public decimal NaturalPrice { get; set; } = 0;
    public string ProductBrandName { get; set; } = string.Empty;
    public bool Situation { get; set; } = false;
    public string? Guarantee { get; set; }
    public long StoreId { get; set; }
    public List<IFormFile> Images { get; set; } = new();
}