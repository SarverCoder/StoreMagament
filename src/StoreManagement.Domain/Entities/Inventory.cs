using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Inventory : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int StoreId { get; set; }
    public Store Store { get; set; }
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; }
    public DateTime LastRestockDate { get; set; }
}