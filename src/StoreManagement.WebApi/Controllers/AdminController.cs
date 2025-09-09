using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Helpers.SmsProvider;
using StoreManagement.Application.Models.Admins;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly ISmsProvider _smsProvider;

    public AdminController(IAdminService adminService, ISmsProvider smsProvider)
    {
        _adminService = adminService;
        _smsProvider = smsProvider;
    }

    [HttpPost("login-admin")]
    public async Task<IActionResult> LoginAdmin(AdminLoginDto dto)
    {
        return Ok(await _adminService.LoginAsync(dto));
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] AdminChangePasswordDto dto)
    {
        var result = await _adminService.ChangePasswordAdminAsync(dto);

        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAdmin(CreateAdminDto dto)
    {
        return Ok(await _adminService.CreateAdminAsync(dto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAdminById(long id)
    {
        return Ok(await _adminService.GetAdminById(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetAdmins()
    {
        return Ok(await _adminService.GetAllAdminsAsync());
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAdmin(long id, UpdateAdminDto dto)
    {
        return Ok(await _adminService.UpdateAdminAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAdmin(long id)
    {
        return Ok(await _adminService.DeleteAdminAsync(id));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> AuthMe()
    {
        return Ok(await _adminService.GetCurrentUserAsync());
    }

    [HttpPost("sms-send")]
    public async Task<IActionResult> SmsSend(AdminRequestSmsDto dto)
    {
        var result = await _smsProvider.SendSmsAsync(dto.phone_number, dto.message);

        return Ok(result.id);
    }

    [HttpPost("sms-batch")]
    public async Task<IActionResult> SmsBatch(AdminRequestBatchDto dto)
    {
        var result = await _smsProvider.SendSmsBatchAsync(dto.messages, 3);

        return Ok(result.id);
    }
}
