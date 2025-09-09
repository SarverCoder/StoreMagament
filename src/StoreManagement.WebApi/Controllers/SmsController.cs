using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Smss;
using StoreManagement.Application.Services;
using System.Text.Json;
using StoreManagement.Application.Helpers.SmsProvider;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SmsController : ControllerBase
{
    private readonly ISmsService _smsService;
    private readonly ISmsTokenProvider _smsTokenService;
    private readonly ILogger<SmsController> _logger;

    public SmsController(ISmsService smsService,
        ISmsTokenProvider smsTokenService, ILogger<SmsController> logger)
    {
        _smsService = smsService;
        _smsTokenService = smsTokenService;
        _logger = logger;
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

    [HttpGet("sms-send-history/{storeId}")]
    public async Task<IActionResult> SmsSendHistory(long storeId)
    {
        return Ok(await _smsService.GetSmsHistoryByStoreIdAsync(storeId));
    }

    [HttpPost("send")]
    public async Task<IActionResult> SmsSend(long userId, SmsRequest request)
    {
        var result = await _smsService.SendSmsFromStoreAsync(userId, request);

        return Ok(result);
    }

    [HttpPost("send-batch")]
    public async Task<IActionResult> SendSmsBatch(long userId,SmsBatchRequestDto request)
    {
        return Ok(await _smsService.SendBatchSmsFromStoreAsync(userId, request));
    }
    
    [HttpPost("callback")]
    public async Task<IActionResult> SmsCallback([FromBody] SmsCallback callback)
    {
       
            _logger.LogInformation($"SMS callback qabul qilindi: {JsonSerializer.Serialize(callback)}");

            // Bu yerda callback ma'lumotlarini database ga saqlashingiz yoki
            // boshqa kerakli amallarni bajarishingiz mumkin

            switch (callback.status)
            {
                case "DELIVRD":
                    _logger.LogInformation($"SMS muvaffaqiyatli yetkazildi. Phone: {callback.phone_number}");
                    break;
                case "UNDELIV":
                    _logger.LogWarning($"SMS yetkazilmadi. Phone: {callback.phone_number}");
                    break;
                default:
                    _logger.LogInformation($"SMS holati: {callback.status}. Phone: {callback.phone_number}");
                    break;
            }

            return Ok(new { message = "Callback qabul qilindi" });
      
    }

    [HttpGet("token-status")]
    public async Task<IActionResult> GetTokenStatus()
    {
        var token = await _smsTokenService.GetValidTokenAsync();
        return Ok(new { message = "Token aktiv", tokenExists = !string.IsNullOrEmpty(token) });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
        _smsTokenService.ClearToken();
        var newToken = await _smsTokenService.GetValidTokenAsync();
        return Ok(new { message = "Token yangilandi", tokenExists = !string.IsNullOrEmpty(newToken) });
    }

}
