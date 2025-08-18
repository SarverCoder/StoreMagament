using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class Customer : BaseEntity
{
    public string? CustomerName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public CustomerType CustomerStatus { get; set; }
    public DateTime? DateOfBirth { get; set; }

    public long StoreId { get; set; }
    public Store Store { get; set; }

    public ICollection<Order> Orders { get; set; }
}