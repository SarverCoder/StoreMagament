using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Category : BaseEntity
{
    public ICollection<CategoryTranslation> Translations { get; set; }
    public ICollection<Product> Products { get; set; }  
}