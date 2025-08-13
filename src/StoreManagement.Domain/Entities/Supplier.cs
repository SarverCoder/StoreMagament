using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Supplier : BaseEntity
{
    public string CompanyName { get; set; }
    public string ContactPerson { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }

    public ICollection<Product> Products { get; set; }
}