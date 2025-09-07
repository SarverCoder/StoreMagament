using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Helpers.GenerateJwt;
using StoreManagement.Application.Helpers.PasswordHasher;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Users;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;
using System.Security.Claims;

namespace StoreManagement.Application.Services.Implementations;

public class UserService : IUserService
{

    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenHandler _jwtTokenHandler;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(DatabaseContext context, IMapper mapper, IPasswordHasher passwordHasher, IJwtTokenHandler jwtTokenHandler, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
        _jwtTokenHandler = jwtTokenHandler;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<ApiResult<string>> RegisterUserAsync(RegisterUserDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.PhoneNumber == dto.PhoneNumber);

        if (user is not null)
        {
            throw new ValidationException("Bu nomer oldin royxatdan otgan");
        }

        var salt = Guid.NewGuid().ToString();
        var hash = _passwordHasher.Encrypt(dto.Password, salt);

        var newUser = new User
        {
            FullName = dto.FullName,
            Address = dto.Address,
            PhoneNumber = dto.PhoneNumber,
            DateOfBirth = dto.DateOfBirth,
            PasswordSalt = salt,
            PasswordHash = hash,
            UserRole = UserRole.User

        };

        await _context.Users.AddAsync(newUser);
        await _context.SaveChangesAsync();


        return ApiResult<string>.Success("Successfully created");
    }

    public async Task<LoginUserResponseDto> LoginUserAsync(LoginUserDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.PhoneNumber == dto.PhoneNumber);

        if (user is null)
        {
            throw new ValidationException("PhoneNumber or password wrong");
        }

        if (!_passwordHasher.Verify(user.PasswordHash, dto.Password, user.PasswordSalt))
        {
            throw new ValidationException("PhoneNumber or password wrong");
        }

        var accessToken = _jwtTokenHandler.GenerateAccessToken(user, Guid.NewGuid().ToString());
        var refreshToken = _jwtTokenHandler.GenerateRefreshToken();

        return new LoginUserResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            DateOfBirth = user.DateOfBirth,
            Address = user.Address,
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };

    }

    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        var users = await _context.Users.ToListAsync();
        return _mapper.Map<List<UserDto>>(users);
    }

    public async Task<UserDto> GetUserByIdAsync(long id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);

        if (user is null)
            throw new NotFoundException("Foydalanuvchi topilmadi");

        return _mapper.Map<UserDto>(user);
    }

    public async Task<ApiResult<string>> UpdateUserAsync(long userId, UpdateUserDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);

        if (user is null)
            throw new NotFoundException("Foydalanuvchi topilmadi");

        user.FullName = dto.FullName;
        user.DateOfBirth = dto.DateOfBirth;
        user.Address = dto.Address;

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("User updated successfully");
    }

    public async Task<ApiResult<CurrentUserDto>> GetCurrentUserAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;

        if (httpContext == null || httpContext.User.Identity?.IsAuthenticated != true)
            return ApiResult<CurrentUserDto>.Failure(new[] { "User is not authenticated" });

        // user_type claimni tekshiramiz
        var userType = httpContext.User.FindFirst(CustomClaimNames.UserType)?.Value;
        if (userType != "User")
            throw new ForbiddenException("You are not allowed to access this resource");

        // JWT token ichidan userId claimni olamiz
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return ApiResult<CurrentUserDto>.Failure(new[] { "Invalid token" });

        var userId = long.Parse(userIdClaim.Value);

        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return ApiResult<CurrentUserDto>.Failure(new[] { "User not found" });

        var response = new CurrentUserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            DateOfBirth = user.DateOfBirth,
            Address = user.Address,
            UserRole = user.UserRole,
            IsActive = user.IsActive
        };

        return ApiResult<CurrentUserDto>.Success(response);
    }
}