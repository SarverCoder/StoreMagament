using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Store : Auditable
{
    public string StoreName { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Direction { get; set; }
    public bool IsBranch { get; set; }

    public long? BaseStoreId { get; set; }
    public Store? BaseStore { get; set; }

    public long? OwnerId { get; set; }
    public Employee? Owner { get; set; }

    public string? LogoPath { get; set; }
    public string? Color { get; set; }

    public bool IsDemo { get; set; }
    public bool IsBlocked { get; set; }

    public long? AdminId { get; set; }
    public Admin? Admin { get; set; }

        
    public ICollection<Order> Orders { get; set; }  
    public ICollection<Customer> Customers { get; set; }    
    public ICollection<Product> Products { get; set; }      
    public ICollection<Employee> Employees { get; set; }
}