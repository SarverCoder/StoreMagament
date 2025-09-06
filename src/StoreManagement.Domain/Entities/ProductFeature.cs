using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class ProductFeature : BaseEntity
{
    public long ProductId { get; set; }
    public Product Product { get; set; }
    
    public string Language { get; set; }

    public string Feature { get; set; } 
}   