using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Users;

namespace StoreManagement.Application.Services;

public interface IUserService
{
    Task<ApiResult<string>> RegisterUserAsync(RegisterUserDto dto);
    Task<LoginUserResponseDto> LoginUserAsync(LoginUserDto  dto);
    Task<List<UserDto>> GetAllUsersAsync();
    Task<UserDto> GetUserByIdAsync(long id);
    Task<ApiResult<string>> UpdateUserAsync(long userId, UpdateUserDto  dto);
    Task<ApiResult<CurrentUserDto>> GetCurrentUserAsync();

}