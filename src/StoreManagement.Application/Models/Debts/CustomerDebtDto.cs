namespace StoreManagement.Application.Models.Debts;

public class CustomerDebtDto
{
    public long CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public decimal DebtAmount { get; set; }
    public DateTime DateTime { get; set; }
    public string? Notes { get; set; }
}