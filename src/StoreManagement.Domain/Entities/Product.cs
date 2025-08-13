namespace StoreManagement.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public ProductCategory Category { get; set; }
    public int StockQuantity { get; set; }
    public string Dimensions { get; set; }
    public string Color { get; set; }
    public string Material { get; set; }
    public string SKU { get; set; }
    public string ImageUrl { get; set; }
    public bool IsActive { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; }
}