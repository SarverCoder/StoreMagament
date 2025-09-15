using StoreManagement.Application.Models;

namespace StoreManagement.Application.Services;

public interface IVerificationService
{
    Task<ApiResult<string>> SendVerificationCodeAsync(string phoneNumber);
    Task<ApiResult<string>> VerifyCode(string phoneNumber, string code);
}