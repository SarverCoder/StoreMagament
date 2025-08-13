using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public PaymentMethod Method { get; set; }
    public string TransactionId { get; set; }
    public PaymentStatus Status { get; set; }
}