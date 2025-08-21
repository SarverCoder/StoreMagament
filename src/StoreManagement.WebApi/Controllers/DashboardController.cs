using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Services;
using StoreManagement.Domain.Enums;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DashboardController : ControllerBase
{

    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary-to-date/{storeId}")]
    public async Task<IActionResult> GetAllInfo(long storeId)
    {
        return Ok(await _dashboardService.GetSummaryAsync(storeId));
    }

    [HttpGet("top-products/{storeId}")]
    public async Task<IActionResult> GetTopProducts(long storeId,string language, int limit = 5)
    {
        return Ok(await _dashboardService.GetTopProductsAsync(storeId, limit, language));
    }

    [HttpGet("quick-stats/{storeId}")]
    public async Task<IActionResult> GetQuick(long storeId)
    {
        return Ok(await _dashboardService.GetQuickStatsAsync(storeId));
    }
    [HttpGet("last-activity/{storeId}")]
    public async Task<IActionResult> GetLastActivityWithStatus(long storeId,OrderStatus status)
    {
        return Ok(await _dashboardService.GetLastActivityAsync(storeId, status));
    }

    [HttpGet("top-sellers/{storeId}")]
    public async Task<IActionResult> GetTopSellers(long storeId)
    {
        return Ok(await _dashboardService.GetTopSellersAsync(storeId));
    }


}
