using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class Order : BaseEntity
{
    public long CustomerId { get; set; }
    public Customer Customer { get; set; }
    public long? EmployeeId { get; set; }
    public User Employee { get; set; }  
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? DeliveryDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public string DeliveryAddress { get; set; }
    public string Notes { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; }
}