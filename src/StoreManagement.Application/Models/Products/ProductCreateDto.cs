using Microsoft.AspNetCore.Http;

namespace StoreManagement.Application.Models.Products;

public class ProductCreateDto
{
    public string? Translations { get; set; }
    public string ProductSize { get; set; }
    public long ProductCount { get; set; }
    public decimal SellPrice { get; set; } = 0;
    public decimal NaturalPrice { get; set; } = 0;
    public string ProductBrandName { get; set; } = string.Empty;
    public bool Situation { get; set; } = false;
    public long StoreId { get; set; }
    public List<IFormFile> Images { get; set; } = new();
}