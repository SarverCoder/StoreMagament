using StoreManagement.Application.Models.Dashboards;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(long storeId);
    Task<List<TopProductDto>> GetTopProductsAsync(long storeId, int limit = 5, string lang = "uz");
    Task<QuickStatsDto> GetQuickStatsAsync(long storeId, DateTime? nowUtc = null);
    Task<LastActivityDto> GetLastActivityAsync(long storeId, OrderStatus status);
    Task<List<SellerReportDto>> GetTopSellersAsync(long storeId);
}