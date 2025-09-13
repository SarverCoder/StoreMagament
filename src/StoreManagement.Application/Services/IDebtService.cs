using StoreManagement.Application.Models.Debts;
using StoreManagement.Application.Models.Payments;

namespace StoreManagement.Application.Services;

public interface IDebtService
{
    Task<List<OrderTransactionDto>> GetOrderTransactionsAsync(long storeId);
    Task<List<CustomerDebtDto>> GetCustomerDebtsAsync(long storeId);
    Task<List<PartnerDebtDto>> GetPartnerDebtsAsync(long storeId, string language);
    Task<bool> PayDebtAsync(long debtId, decimal amount);
    Task<bool> CloseDebtAsync(long debtId);
    Task<List<PaymentDto>> GetPaymentAsync(long storeId, string language);
}       