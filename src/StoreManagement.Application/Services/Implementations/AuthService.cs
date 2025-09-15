using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Helpers.GenerateJwt;
using StoreManagement.Application.Helpers.PasswordHasher;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Auths;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;
using System.Security.Claims;
using StoreManagement.Application.Models.Resets;

namespace StoreManagement.Application.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenHandler _jwtTokenHandler;
    private readonly DatabaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(
        IPasswordHasher passwordHasher,
        IJwtTokenHandler jwtTokenHandler,
        DatabaseContext context, 
        IHttpContextAccessor httpContextAccessor)
    {
        _passwordHasher = passwordHasher;
        _jwtTokenHandler = jwtTokenHandler;
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ApiResult<string>> RegisterAsync(CreateRequestUserDto model)
    {
        var existingUser = await _context.Employees
            .FirstOrDefaultAsync(e => e.UserName == model.UserName || e.PhoneNumber == model.PhoneNumber);

        if (existingUser != null)
        {
            return ApiResult<string>.Failure(["Bu username yoki telefon raqami allaqachon ro'yxatdan o'tgan"]);
        }
        var salt = Guid.NewGuid().ToString();
        var hash = _passwordHasher.Encrypt(model.Password, salt);

        var employee = new Employee
        {
            FullName = model.FullName,
            UserName = model.UserName,
            PhoneNumber = model.PhoneNumber,
            PasswordHash = hash,
            PasswordSalt = salt,
            DateOfBirth = model.DateOfBirth,
            IsGlobalAdmin = model.IsGlobalAdmin,
            StoreId = model.StoreId,
            EmployeeRole = model.EmployeeStatus
        };

        await _context.AddAsync(employee);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Email ro'yxagtdan otdi");
    }

    public async Task<ApiResult<LoginResponseDto>> LoginAsync(LoginDto model)
    {
        var user = await _context.Employees.FirstOrDefaultAsync(x => x.UserName == model.UserName);

        if (user is null)
        {
            return ApiResult<LoginResponseDto>.Failure(["Username or Password wrong"]);
        }

        if (!_passwordHasher.Verify(user.PasswordHash, model.Password, user.PasswordSalt))
            return ApiResult<LoginResponseDto>.Failure(new[] { "Username     or Password wrong" });


        var accessToken = _jwtTokenHandler.GenerateAccessToken(user, Guid.NewGuid().ToString());
        var refreshToken = _jwtTokenHandler.GenerateRefreshToken();

        return ApiResult<LoginResponseDto>.Success(new LoginResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            UserName = user.UserName,
            PhoneNumber = user.PhoneNumber,
            DateOfBirth = user.DateOfBirth,
            StoreId = user.StoreId,
            RoleType = user.EmployeeRole,
            AccessToken = accessToken,
            RefreshToken = refreshToken,

        });
    }

    public async Task<ApiResult<TokenDto>> RefreshTokenAsync(string refreshToken)
    {
        // 1. RefreshToken bo‘yicha userni topamiz
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.RefreshToken == refreshToken);

        if (employee is null)
            return ApiResult<TokenDto>.Failure(["Invalid refresh token"]);

        // 2. Refresh token muddati tugaganmi?
        if (!employee.TokenExpiryTime.HasValue || employee.TokenExpiryTime < DateTime.UtcNow)
            return ApiResult<TokenDto>.Failure(["Refresh token has expired"]);

        // 3. Yangi access token va refresh token yaratamiz
        var newAccessToken = _jwtTokenHandler.GenerateAccessToken(employee, Guid.NewGuid().ToString());
        var newRefreshToken = _jwtTokenHandler.GenerateRefreshToken();

        // 4. Employee'ni yangilaymiz
        employee.RefreshToken = newRefreshToken;
        employee.TokenExpiryTime = DateTime.UtcNow.AddDays(7); // masalan 7 kun amal qiladi
        await _context.SaveChangesAsync();

        // 5. Response qaytaramiz
        var result = new TokenDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        };

        return ApiResult<TokenDto>.Success(result);
    }

    public async Task<ApiResult<string>> ChangePasswordAsync(ChangePasswordDto dto)
    {
        // 1. Foydalanuvchini topamiz
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.UserName == dto.UserName);

        if (employee is null)
            return ApiResult<string>.Failure(["User not found"]);

        // 2. Eski parolni tekshiramiz
        var oldPasswordHash = _passwordHasher.Encrypt(dto.OldPassword, employee.PasswordSalt);
        if (oldPasswordHash != employee.PasswordHash)
            return ApiResult<string>.Failure(["Old password is incorrect"]);

        // 3. Yangi salt va hash yaratamiz
        var newSalt = Guid.NewGuid().ToString();
        var newPasswordHash = _passwordHasher.Encrypt(dto.NewPassword, newSalt);

        // 4. Employee ma’lumotlarini yangilaymiz
        employee.PasswordSalt = newSalt;
        employee.PasswordHash = newPasswordHash;

        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Password changed successfully");
    }

    public async Task<ApiResult<CurrentEmployeeDto>> GetCurrentUserAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;

        if (httpContext == null || httpContext.User.Identity?.IsAuthenticated != true)
            return ApiResult<CurrentEmployeeDto>.Failure(["User is not authenticated"]);

        var userType = httpContext.User.FindFirst(CustomClaimNames.UserType)?.Value;
        if (userType != "Employee")
            throw new ForbiddenException("You are not allowed to access this resource");

        // JWT token ichidagi userId claimni olamiz
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return ApiResult<CurrentEmployeeDto>.Failure(["Invalid token"]);

        var userId = long.Parse(userIdClaim.Value);

        var employee = await _context.Employees.FindAsync(userId);
        if (employee == null)
            return ApiResult<CurrentEmployeeDto>.Failure(["User not found"]);

        var response = new CurrentEmployeeDto
        {
            Id = employee.Id,
            FullName = employee.FullName,
            UserName = employee.UserName,
            PhoneNumber = employee.PhoneNumber,
            DateOfBirth = employee.DateOfBirth,
            RoleType = employee.EmployeeRole,
            Salary = employee.Salary,
            Precent = employee.Precent,
            IsGlobalAdmin = employee.IsGlobalAdmin,
            StoreId = employee.StoreId,
            CreatedAt = employee.HireDate
        };

        return ApiResult<CurrentEmployeeDto>.Success(response);
    }

    public async Task<ApiResult<string>> RestorePasswordAsync(RestorePasswordDto dto)
    {
        // 1. Foydalanuvchini telefon raqam orqali topamiz
        var employee = await _context.Employees
            .FirstOrDefaultAsync(e => e.PhoneNumber == dto.PhoneNumber);

        if (employee is null)
            return ApiResult<string>.Failure(["User with this phone number not found"]);

        // 2. Parollar mosligini tekshiramiz
        if (dto.NewPassword != dto.ConfirmPassword)
            return ApiResult<string>.Failure(["Passwords do not match"]);

        // 3. Yangi salt va hash yaratamiz
        var newSalt = Guid.NewGuid().ToString();
        var newPasswordHash = _passwordHasher.Encrypt(dto.NewPassword, newSalt);

        // 4. Employee parolini yangilaymiz
        employee.PasswordSalt = newSalt;
        employee.PasswordHash = newPasswordHash;

        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();

        // 5. Response qaytaramiz
        return ApiResult<string>.Success("Password restored successfully");
    }
}