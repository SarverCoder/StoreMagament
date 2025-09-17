
using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class BalanceTransaction : BaseEntity
{
    public long StoreId { get; set; }
    public Store Store { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public TransactionStatus Status { get; set; }    
        
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}