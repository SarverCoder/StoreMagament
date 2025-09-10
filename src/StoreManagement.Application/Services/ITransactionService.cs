using StoreManagement.Application.Models.Transactions;

namespace StoreManagement.Application.Services;

public interface ITransactionService
{
    Task<BalanceInfoDto> GetStoreBalanceAsync(long storeId);
    Task<string> TransactionBalanceAsync(BalanceTopUpRequest dto);
    Task<List<TransactionDto>> GetTransactionsAsync(long storeId);
}