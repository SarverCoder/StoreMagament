using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class Order : Auditable
{
    public long CustomerId { get; set; }
    public Customer Customer { get; set; }
    public long? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public long? StoreId { get; set; }
    public Store Store { get; set; }

    public bool IsAllowSms { get; set; } = false;    

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? ReadyDate { get; set; }
    public OrderStatus Status { get; set; }



    public decimal AdvancePayment { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OriginalAmount { get; set; }
    public decimal RemainingAmount { get; set; }


    public int ReminingDate { get; set; }
    public string? Notes { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? UpdatedAt { get; set; } 

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<Debt> Debts { get; set; } = new List<Debt>();
}