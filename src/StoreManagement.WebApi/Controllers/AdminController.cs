using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Helpers.SmsProvider;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Admins;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly ISmsProvider _smsProvider;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AdminController(IAdminService adminService, ISmsProvider smsProvider, IHttpContextAccessor httpContextAccessor)
    {
        _adminService = adminService;
        _smsProvider = smsProvider;
        _httpContextAccessor = httpContextAccessor;
    }

    private string GetBaseUrl()
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        if (request == null)
            return string.Empty;

        return $"{request.Scheme}://{request.Host}";
    }


    private void SetImagesBaseUrl(AdminDto admin)
    {
        if (admin?.PhotoPath == null)
            return;

        var baseUrl = GetBaseUrl();

        admin.PhotoPath = $"{baseUrl}{admin.PhotoPath}";

    }

    private void SetImagesBaseUrl(IEnumerable<AdminDto> admin)
    {
        if (admin == null)
            return;

        foreach (var item in admin)
            SetImagesBaseUrl(item);
    }

    private void SetImagesBaseUrl(ApiResult<CurrentAdminDto> admin)
    {
        if (admin.Result.PhotoPath == null)
            return;

        var baseUrl = GetBaseUrl();

        admin.Result.PhotoPath = $"{baseUrl}{admin.Result.PhotoPath}";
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

    [Authorize(Roles = "SuperAdmin")]
    [HttpPost]
    public async Task<IActionResult> CreateAdmin(CreateAdminDto dto)
    {
        return Ok(await _adminService.CreateAdminAsync(dto));
    }

    [Authorize(Roles = "SuperAdmin,Operator,Seller,Developer")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAdminById(long id)
    {
        var result = await _adminService.GetAdminById(id);

        SetImagesBaseUrl(result);

        return Ok(result);
    }

    [Authorize(Roles = "SuperAdmin,Developer")]
    [HttpGet]
    public async Task<IActionResult> GetAdmins()
    {
        var result = await _adminService.GetAllAdminsAsync();

        SetImagesBaseUrl(result);

        return Ok(result);
    }

    [Authorize(Roles = "SuperAdmin,Developer")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAdmin(long id, UpdateAdminDto dto)
    {
        return Ok(await _adminService.UpdateAdminAsync(id, dto));
    }

    [Authorize(Roles = "SuperAdmin,Developer")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAdmin(long id)
    {
        return Ok(await _adminService.DeleteAdminAsync(id));
    }

    [Authorize]
    [HttpPatch("{id}")]
    public async Task<IActionResult> UploadAdminPhoto(long id, IFormFile photo)
    {
        return Ok(await _adminService.UploadPhotoAsync(id, photo));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> AuthMe()
    {
        var result = await _adminService.GetCurrentUserAsync();

        SetImagesBaseUrl(result);

        return Ok(result);
    }

    [Authorize(Roles = "SuperAdmin,Operator,Seller,Developer")]
    [HttpPost("sms-send")]
    public async Task<IActionResult> SmsSend(AdminRequestSmsDto dto)
    {
        var result = await _smsProvider.SendSmsAsync(dto.phone_number, dto.message);

        return Ok(result.id);
    }

    [Authorize(Roles = "SuperAdmin,Operator,Seller,Developer")]
    [HttpPost("sms-batch")]
    public async Task<IActionResult> SmsBatch(AdminRequestBatchDto dto)
    {
        var result = await _smsProvider.SendSmsBatchAsync(dto.messages, 3);

        return Ok(result.id);
    }
}
