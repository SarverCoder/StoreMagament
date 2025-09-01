using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Smss;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SmsController : ControllerBase
{
    private readonly ISmsService _smsService;

    public SmsController(ISmsService smsService)
    {
        _smsService = smsService;
    }

    [HttpPost("buy-sms/{storeId}")]
    public async Task<IActionResult> BuySms(long storeId, BuySmsDto dto)
    {
        return Ok(await _smsService.BuySmsAsync(storeId, dto));
    }

    [HttpGet("history-sms/{storeId}")]
    public async Task<IActionResult> SmsHistory(long storeId)
    {
        return Ok(await _smsService.GetPurchaseHistoryAsync(storeId));
    }

}
