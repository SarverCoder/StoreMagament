using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Product : Auditable
{
    public string? ProductSize { get; set; }
    public long ProductCount { get; set; } 
    public decimal SellPrice { get; set; } 
    public decimal NaturalPrice { get; set; }   
    public string? ProductBrandName { get; set; }
    public bool Situation { get; set; } = false;

    public Category Category { get; set; }
    public long CategoryId { get; set; }

    public long? StoreId { get; set; }
    public Store Store { get; set; }

    public ICollection<Image> Images { get; set; }
    public ICollection<ProductTranslation> Translations { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
}