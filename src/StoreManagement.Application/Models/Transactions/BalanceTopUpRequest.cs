using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Transactions;

public class BalanceTopUpRequest
{
    public long StoreId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
}