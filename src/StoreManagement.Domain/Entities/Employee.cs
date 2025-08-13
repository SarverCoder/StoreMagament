using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Employee : BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Position { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public DateTime HireDate { get; set; }
    public int? StoreId { get; set; }
    public Store Store { get; set; }

    public ICollection<Order> Orders { get; set; }
}