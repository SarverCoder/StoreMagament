using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Helpers.GenerateJwt;
using StoreManagement.Application.Helpers.PasswordHasher;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Admins;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace StoreManagement.Application.Services.Implementations;

public class AdminService : IAdminService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenHandler _jwtTokenHandler;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IImageService _imageService;

    public AdminService(DatabaseContext context,
        IMapper mapper,
        IPasswordHasher passwordHasher,
        IJwtTokenHandler jwtTokenHandler1,
        IHttpContextAccessor httpContextAccessor,
        IImageService imageService)
    {
        _context = context;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
        _jwtTokenHandler = jwtTokenHandler1;
        _httpContextAccessor = httpContextAccessor; 
        _imageService = imageService;
    }

    public async Task<AdminResponseDto> LoginAsync(AdminLoginDto loginDto)
    {
        var admin = await _context.Admins.FirstOrDefaultAsync(x => x.UserName == loginDto.UserName);

        if (admin is null)
        {
            throw new ValidationException("Username or password wrong");
        }

        if (!_passwordHasher.Verify(admin.PasswordHash, loginDto.Password, admin.PasswordSalt))
        {
            throw new ValidationException("Username or password wrong");
        }


        var accessToken = _jwtTokenHandler.GenerateAccessToken(admin, Guid.NewGuid().ToString());
        var refreshToken = _jwtTokenHandler.GenerateRefreshToken();

        return new AdminResponseDto
        {
            Id = admin.Id,
            FullName = admin.FullName,
            UserName = admin.UserName,
            PhoneNumber = admin.PhoneNumber,
            AdminRole = admin.AdminRole.ToString(),
            AccessToken = accessToken,
            RefreshToken = refreshToken

        };




    }

    public async Task<ApiResult<string>> ChangePasswordAdminAsync(AdminChangePasswordDto dto)
    {
        var admin = await _context.Admins.FirstOrDefaultAsync(x => x.UserName == dto.UserName);

        if (admin is null)
        {
            throw new ValidationException("Admin not found");
        }

        var oldPasswordHash = _passwordHasher.Encrypt(dto.OldPassword, admin.PasswordSalt);

        if (oldPasswordHash != admin.PasswordHash)
        {
            return ApiResult<string>.Failure(["Old password is incorrect"]);
        }

        var newSalt = Guid.NewGuid().ToString();
        var newPasswordHash = _passwordHasher.Encrypt(dto.NewPassword, newSalt);

        // 4. Employee ma’lumotlarini yangilaymiz
        admin.PasswordSalt = newSalt;
        admin.PasswordHash = newPasswordHash;

        _context.Admins.Update(admin);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Password changed successfully");

        }

    public async Task<ApiResult<string>> CreateAdminAsync(CreateAdminDto dto)
    {
        var existingAdmin = await _context.Admins.AnyAsync(x => x.UserName == dto.UserName);

        if (existingAdmin)
        {
            throw new ValidationException("Bunday usernameda admin maavjud");
        }

        var salt = Guid.NewGuid().ToString();
        var hash = _passwordHasher.Encrypt(dto.Password, salt);

        var admin = new Admin()
        {
            FullName = dto.FullName,
            UserName = dto.UserName,
            PhoneNumber = dto.PhoneNumber,
            PasswordHash = hash,
            PasswordSalt = salt,
            AdminRole = dto.AdminRole,
        };

        await _context.Admins.AddAsync(admin);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Admin yaratildi");
    }

    public async Task<AdminDto> GetAdminById(long id)
    {
        var admin = await _context.Admins.Include(x => x.Stores).FirstOrDefaultAsync(x => x.Id == id);

        if (admin is null)
        {
            throw new NotFoundException("Admin not found");
        }

        var res = _mapper.Map<AdminDto>(admin);

        return res;
    }

    public async Task<List<AdminDto>> GetAllAdminsAsync()
    {
        var admins = await _context.Admins
            .Include(x => x.Stores).ToListAsync();

        var res = _mapper.Map<List<AdminDto>>(admins);

        return res;
    }

    public async Task<ApiResult<string>> UpdateAdminAsync(long id, UpdateAdminDto dto)
    {
        var admin = await _context.Admins.FirstOrDefaultAsync(x => x.Id == id);

        if (admin is null)
        {
            throw new NotFoundException("Admin not found");
        }

        _mapper.Map(dto, admin);

        await _context.SaveChangesAsync();
        
        return ApiResult<string>.Success("Admin updated");
    }

    public async Task<ApiResult<string>> DeleteAdminAsync(long id)
    {
        var admin = await _context.Admins.FirstOrDefaultAsync(x => x.Id == id);

        if (admin is null)
        {
            throw new NotFoundException("Admin not found");
        }

        _context.Remove(admin);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Admin deleted");
    }

    public async Task<ApiResult<CurrentAdminDto>> GetCurrentUserAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;

        if (httpContext == null || httpContext.User.Identity?.IsAuthenticated != true)
            return ApiResult<CurrentAdminDto>.Failure(new[] { "User is not authenticated" });

        var userType = httpContext.User.FindFirst(CustomClaimNames.UserType)?.Value;
        if (userType != "Admin")
            throw new ForbiddenException("You are not allowed to access this resource");

        // JWT token ichidagi userId claimni olamiz
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return ApiResult<CurrentAdminDto>.Failure(new[] { "Invalid token" });

        var userId = long.Parse(userIdClaim.Value);

        var admin = await _context.Admins.FindAsync(userId);
        if (admin == null)
            return ApiResult<CurrentAdminDto>.Failure(new[] { "User not found" });

        var response = new CurrentAdminDto
        {
            Id = admin.Id,
            FullName = admin.FullName,
            UserName = admin.UserName,
            PhoneNumber = admin.PhoneNumber,
            AdminRole = admin.AdminRole,
            IsActive = admin.IsActive,
            PhotoPath = admin.PhotoPath
        };

        return ApiResult<CurrentAdminDto>.Success(response);
    }

    public async Task<ApiResult<string>> UploadPhotoAsync(long id, IFormFile logo)
    {
        var admin = await _context.Admins.FirstOrDefaultAsync(x => x.Id == id);

        if (admin is null)
        {
            throw new NotFoundException("Admin not found");
        }

        var res = admin.PhotoPath != null && await _imageService.DeleteAdminPhoto(admin.PhotoPath);

        admin.PhotoPath = await _imageService.UploadAdminPhotoAsync(logo);

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Photo successfully uploaded");

    }
}