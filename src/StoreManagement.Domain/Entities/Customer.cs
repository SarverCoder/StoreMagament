using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class Customer : BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }
    public CustomerType Type { get; set; } // VIP, Oddiy, Korxona
    public DateTime RegistrationDate { get; set; }
    public string AdditionalInfo { get; set; }

    public ICollection<Order> Orders { get; set; }
}