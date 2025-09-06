namespace StoreManagement.Application.Models.Products.ProductFeatures;

public class ProductFeatureRequestDto
{
    public long? Id { get; set; }
    public string Language { get; set; }
    public string Feature { get; set; }
}