using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Auths;
using StoreManagement.Application.Models.Resets;

namespace StoreManagement.Application.Services;

public interface IAuthService
{
    Task<ApiResult<string>> RegisterAsync(CreateRequestUserDto model);
    Task<ApiResult<LoginResponseDto>> LoginAsync(LoginDto model);
    Task<ApiResult<TokenDto>> RefreshTokenAsync(string refreshToken);
    Task<ApiResult<string>> ChangePasswordAsync(ChangePasswordDto dto);
    Task<ApiResult<CurrentEmployeeDto>> GetCurrentUserAsync();
    Task<ApiResult<string>> RestorePasswordAsync(RestorePasswordDto dto);

}   