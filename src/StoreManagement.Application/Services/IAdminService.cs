using Microsoft.AspNetCore.Http;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Admins;

namespace StoreManagement.Application.Services;

public interface IAdminService
{
    Task<AdminResponseDto> LoginAsync(AdminLoginDto loginDto);
    Task<ApiResult<string>> ChangePasswordAdminAsync(AdminChangePasswordDto dto);
    Task<ApiResult<string>> CreateAdminAsync(CreateAdminDto dto);
    Task<AdminDto> GetAdminById(long id);
    Task<List<AdminDto>> GetAllAdminsAsync();
    Task<ApiResult<string>> UpdateAdminAsync(long id, UpdateAdminDto dto);
    Task<ApiResult<string>> DeleteAdminAsync(long id);
    Task<ApiResult<CurrentAdminDto>> GetCurrentUserAsync();
    Task<ApiResult<string>> UploadPhotoAsync(long id, IFormFile logo);
}