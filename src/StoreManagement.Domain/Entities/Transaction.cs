using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Transaction : BaseEntity
{
    public long OrderId { get; set; }
    public Order Order { get; set; }

    public long? StoreId { get; set; }
    public Store Store { get; set; }

    public decimal Amount { get; set; }      // Qancha to‘lov bo‘ldi
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    public string PaymentType { get; set; }  // Cash, Card, Bank, va h.k.
    public string Description { get; set; }  // Izoh
}