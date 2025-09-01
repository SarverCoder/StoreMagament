using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Smss;

namespace StoreManagement.Application.Services;

public interface ISmsService
{
    Task<ApiResult<string>> BuySmsAsync(long storeId, BuySmsDto dto);
    Task<List<SmsPurchaseDto>> GetPurchaseHistoryAsync(long storeId);
}   