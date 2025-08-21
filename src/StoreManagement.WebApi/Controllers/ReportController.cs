using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }


    [HttpGet("summary-date/{storeId}")]
    public async Task<IActionResult> GetSummaryWithDate(long storeId, int year, int month)
    {
        var result = await _reportService.MonthlySummaryAsync(storeId, year, month);

        return Ok(result);
    }


    [HttpGet("sellers/{storeId}")]
    public async Task<IActionResult> GetSellersWithDate(long storeId, int year, int month)
    {
        return Ok(await _reportService.MonthlySellerAsync(storeId, year, month));
    }
}
