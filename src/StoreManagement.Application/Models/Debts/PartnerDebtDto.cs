namespace StoreManagement.Application.Models.Debts;

public class PartnerDebtDto
{
    public long Id { get; set; }
    public string? PartnerName { get; set; }  
    public long OrderId { get; set; }
    public int Count { get; set; }
    public string ProductName { get; set; }
    public decimal PaidAmount { get; set; }
    public bool IsFullyPaid { get; set; }
    public decimal DebtAmount { get; set; }   
    public DateTime DateTime { get; set; }
}