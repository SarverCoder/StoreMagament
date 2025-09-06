using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class ProductTranslation : BaseEntity
{
    public long ProductId { get; set; }
    public Product Product { get; set; }

    public string Language { get; set; }

    public string ProductName { get; set; }
    public string? ProductDescription { get; set; }
    public string? CategoryName { get; set; }
    public string? Material { get; set; }
}