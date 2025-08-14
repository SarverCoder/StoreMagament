using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Store : BaseEntity
{
    public string Name { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public string? Email { get; set; }  
    public int StoreEmployeeCount { get; set; } 

    public ICollection<User> Employees { get; set; }
    public ICollection<Inventory> InventoryItems { get; set; }
}