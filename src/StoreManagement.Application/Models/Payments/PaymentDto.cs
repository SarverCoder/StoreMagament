namespace StoreManagement.Application.Models.Payments;

public class PaymentDto
{
    public long Id { get; set; }
    public decimal Amount { get; set; }      // Qancha to‘lov bo‘ldi
    public long DebtId { get; set; }
    public DateTime PaymentDate { get; set; }
    public string BrandName { get; set; }
    public string ProductName { get; set; }
}