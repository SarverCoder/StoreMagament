using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class CategoryTranslation : BaseEntity
{
    public long CategoryId { get; set; }
    public Category Category { get; set; }

    public string Language { get; set; }

    public string CategoryName { get; set; }
}