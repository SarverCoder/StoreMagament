namespace StoreManagement.Application.Models.Products.ProductTranslations;

public class ProductTranslationRequestDto
{
    public long? Id { get; set; }

    public string Language { get; set; }

    public string ProductName { get; set; }

    public string ProductDescription { get; set; }
    public string CategoryName { get; set; }
    public string? Material { get; set; }

}