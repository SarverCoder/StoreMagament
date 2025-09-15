using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Users;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VerificationController : ControllerBase
{
    private readonly IVerificationService _verificationService;

    public VerificationController(IVerificationService verificationService)
    {
        _verificationService = verificationService;
    }

    [HttpPost("send-code")]
    public async Task<IActionResult> SendCode([FromBody] string phoneNumber)
    {
        return Ok(await _verificationService.SendVerificationCodeAsync(phoneNumber));
    }

    [HttpPost("verify-code")]
    public async Task<IActionResult> VerifyCode([FromBody] VerifyDto dto)
    {
        var result = await _verificationService.VerifyCode(dto.PhoneNumber, dto.Code);

        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

}
