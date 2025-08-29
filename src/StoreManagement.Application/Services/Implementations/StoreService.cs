using AutoMapper;
using IdentityModel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Stories;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class StoreService : IStoreService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly IImageService _imageService;

    public StoreService(
        DatabaseContext context,
        IMapper mapper,
        IImageService imageService)
    {
        _context = context;
        _mapper = mapper;
        _imageService = imageService;
    }

    public async Task<ApiResult<string>> CreateAsync(StoreCreateDto dto)
    {
        if (dto == null)
            throw new ValidationException("Store Model cannot be null");

        var entity = _mapper.Map<Store>(dto);

        if (dto.LogoPath != null)
        {
            entity.LogoPath = await _imageService.UploadLogoAsync(dto.LogoPath);
        }

        await _context.Stores.AddAsync(entity);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Store created successfully");
    }

    public async Task<List<StoreGetDto>> GetAllAsync()
    {
        var entities = await _context.Stores
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<List<StoreGetDto>>(entities);
    }

    public async Task<StoreGetDto> GetByIdAsync(long id)
    {
        var entity = await _context.Stores
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (entity == null)
            throw new NotFoundException("Store not found");

        return _mapper.Map<StoreGetDto>(entity);
    }

    public async Task<ApiResult<string>> UpdateAsync(long id, StoreUpdateDto dto)
    {
        var entity = await _context.Stores.FirstOrDefaultAsync(s => s.Id == id);
        if (entity == null)
            throw new NotFoundException("Store not found");

        _mapper.Map(dto, entity);

        var res = entity.LogoPath != null && await _imageService.DeleteLogoAsync(entity.LogoPath);

        entity.LogoPath = await _imageService.UploadLogoAsync(dto.LogoPath);

        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("Store Update successfully");
    }

    public async Task<ApiResult<string>> DeleteAsync(long id)
    {
        var entity = await _context.Stores.FirstOrDefaultAsync(s => s.Id == id);
        if (entity == null)
            throw new NotFoundException("Store topilmadi");

        _context.Stores.Remove(entity);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Store Delete successfully");
    }

    public async Task<ApiResult<string>> UploadLogoAsync(long id, IFormFile logo)
    {
        var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == id);

        if (store is null)
        {
            throw new NotFoundException($"Store not found id : {id}");
        }

        var res = store.LogoPath != null && await _imageService.DeleteLogoAsync(store.LogoPath);

        store.LogoPath = await _imageService.UploadLogoAsync(logo);

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Logo successfully uploaded");
    }
}