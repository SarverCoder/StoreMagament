using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Helpers.GenerateJwt;
using StoreManagement.Application.Helpers.PasswordHasher;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Users;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class UserService : IUserService
{

    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenHandler _jwtTokenHandler;


    public UserService(DatabaseContext context, IMapper mapper, IPasswordHasher passwordHasher, IJwtTokenHandler jwtTokenHandler)
    {
        _context = context;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
        _jwtTokenHandler = jwtTokenHandler;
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
}