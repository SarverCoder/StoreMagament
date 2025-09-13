using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Product : Auditable
{
    public string? Width { get; set; }
    public string? Height { get; set; }
    public string? Length { get; set; }
    public decimal CollectionPrice { get; set; } 
    public long ProductCount { get; set; } 
    public decimal SellPrice { get; set; }      
    public decimal NaturalPrice { get; set; }   
    public string ProductBrandName { get; set; }
    public bool Situation { get; set; } = false;
    public string? Guarantee { get; set; }
    public string? Sku { get; set; }
    public bool? IsDiscount { get; set; }
    public decimal? NewPrice { get; set; }   

    public long StoreId { get; set; }
    public Store Store { get; set; }

    public ICollection<Image> Images { get; set; } = new List<Image>();
    public ICollection<ProductTranslation> Translations { get; set; } = new List<ProductTranslation>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<ProductFeature> ProductFeatures { get; set; } = new List<ProductFeature>();
    public ICollection<ProductRating> ProductRatings { get; set; } = new List<ProductRating>();
    public ICollection<Debt> Debts { get; set; } = new List<Debt>();    
}