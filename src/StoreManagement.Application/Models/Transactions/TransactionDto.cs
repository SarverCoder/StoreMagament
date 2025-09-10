namespace StoreManagement.Application.Models.Transactions;

public class TransactionDto
{
    public long Id { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public string? PaymentMethod { get; set; }
    public string Status { get; set; }

    public DateTime CreatedAt { get; set; }
}