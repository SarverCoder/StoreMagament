using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Inventory : BaseEntity
{
    public long ProductId { get; set; }
    public Product Product { get; set; }
    public long StoreId { get; set; }
    public Store Store { get; set; }
    public int Quantity { get; set; }
    public DateTime LastRestockDate { get; set; }
}