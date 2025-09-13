using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Debt : Auditable   
{
    public long StoreId { get; set; }
    public Store Store { get; set; }
    public long OrderId { get; set; }   
    public Order Order { get; set; }
    public long ProductId { get; set; } 
    public Product Product { get; set; }

    public int Count { get; set; }  
    public decimal DebtAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public bool IsFullyPaid { get; set; }
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}