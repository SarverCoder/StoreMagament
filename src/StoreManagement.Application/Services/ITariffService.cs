using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Tariffs;

namespace StoreManagement.Application.Services;

public interface ITariffService
{

    Task<ApiResult<string>> AssignTariffAsync(long storeId, long tariffId);
    Task<CurrentTariffDto?> GetCurrentTariffAsync(long storeId);
    Task<List<TariffHistoryDto>> GetTariffHistoryAsync(long storeId);
    Task<ApiResult<string>> CreateTariffAsync(CreateTariffDto dto);
    Task<List<TariffDto>> GetTariffListAsync();
    Task<TariffDto> GetTariffByIdAsync(long id);
    Task<ApiResult<string>> UpdateTariffAsync(long id, UpdateTariffDto dto);
    Task<ApiResult<string>> DeleteTariffAsync(long id);
}