using Microsoft.Extensions.Caching.Memory;
using StoreManagement.Application.Helpers.SmsProvider;
using StoreManagement.Application.Models;
using System.Text.RegularExpressions;
using StoreManagement.Domain.Exceptions;


namespace StoreManagement.Application.Services.Implementations;

public class VerificationService : IVerificationService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ISmsProvider _smsProvider;

    public VerificationService(IMemoryCache memoryCache, ISmsProvider smsProvider)
    {
        _memoryCache = memoryCache;
        _smsProvider = smsProvider;
    }

    public async Task<ApiResult<string>> SendVerificationCodeAsync(string phoneNumber)
    {
        if (!IsValidPhoneNumber(phoneNumber))
        {
            throw new ValidationException("Phone number must be in format +998XXXXXXXXX");
        }

        var code = new Random().Next(100000, 999999);

        var sms = $"Mebelim.uz saytida telefon raqamini tasdiqlash uchun kod: " +
                  $"{code}. Ushbu kodni hech kimga bermang!";

        _memoryCache.Set(phoneNumber, code, TimeSpan.FromMinutes(3));

        var res = await _smsProvider.SendSmsAsync(phoneNumber, sms);

        return ApiResult<string>.Success("Code sent to phone");

    }

    public Task<ApiResult<string>> VerifyCode(string phoneNumber, string code)
    {
        if (!IsValidPhoneNumber(phoneNumber))
        {
            throw new ValidationException("Phone number must be in format +998XXXXXXXXX");
        }

        if (_memoryCache.TryGetValue(phoneNumber, out int cachedCode))
        {
            if (cachedCode.ToString() == code)
            {
                _memoryCache.Remove(phoneNumber); // bir marta ishlatilgach o‘chiramiz
                return Task.FromResult(ApiResult<string>.Success($"{phoneNumber}"));
            }

            return Task.FromResult(ApiResult<string>.Failure(["Invalid verification code."]));
        }

        return Task.FromResult(ApiResult<string>.Failure(["Verification code expired or not found."]));
    }

    public bool IsValidPhoneNumber(string phoneNumber)
    {
        return Regex.IsMatch(phoneNumber, @"^\+998[0-9]{9}$");
    }
}