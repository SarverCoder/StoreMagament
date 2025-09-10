using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class BalanceTransaction : BaseEntity
{
    public long StoreId { get; set; }
    public Store Store { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
    public string? PaymentMethod { get; set; } 

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}