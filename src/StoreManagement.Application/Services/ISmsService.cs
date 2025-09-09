using StoreManagement.Application.Models;
using StoreManagement.Application.Models.SmsHistories;
using StoreManagement.Application.Models.Smss;

namespace StoreManagement.Application.Services;

public interface ISmsService
{
    Task<ApiResult<string>> BuySmsAsync(long storeId, BuySmsDto dto);
    Task<List<SmsPurchaseDto>> GetPurchaseHistoryAsync(long storeId);   
    Task<ApiResult<string>> SendSmsFromStoreAsync(long userId, SmsRequest dto);   
    Task<ApiResult<string>> SendBatchSmsFromStoreAsync(long userId, SmsBatchRequestDto dto);
    Task<List<SmsHistoryDto>> GetSmsHistoryByStoreIdAsync(long storeId);
}   