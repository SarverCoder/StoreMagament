namespace StoreManagement.Domain.Entities;

public class Category
{
    public ICollection<CategoryTranslation> Translations { get; set; }
    public ICollection<Product> Products { get; set; }  
}