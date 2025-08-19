using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class Payment : BaseEntity
{
    public decimal Amount { get; set; }
    public PaymentType PaymentType { get; set; } // To'lov turi (masalan, "Cash", "Card", "BankTransfer")
    public string Status { get; set; } // Holati (masalan, "Pending", "Completed", "Failed")
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow; // To'lov sanasi
    public long OrderId { get; set; } // Bog'langan buyurtma
    public Order Order { get; set; }
    public string TransactionId { get; set; } // Tranzaksiya ID (ixtiyoriy, masalan, karta to'lovi uchun)
}