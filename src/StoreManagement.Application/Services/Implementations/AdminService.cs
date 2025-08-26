using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Helpers.GenerateJwt;
using StoreManagement.Application.Helpers.PasswordHasher;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Admins;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class AdminService : IAdminService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;

    public AdminService(DatabaseContext context,
        IMapper mapper,
        IPasswordHasher passwordHasher,
        IJwtTokenHandler jwtTokenHandler)
    {
        _context = context;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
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
}