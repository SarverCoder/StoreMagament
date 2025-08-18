using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class OrderItem : BaseEntity
{
   
    public long OrderId { get; set; }   
    public Order Order { get; set; }
    public long ProductId { get; set; } 
    public Product Product { get; set; }
    public int Quantity { get; set; }
    public decimal SalePrice { get; set; }
    public decimal Discount { get; set; }
}