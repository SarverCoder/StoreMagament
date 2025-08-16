using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Stories;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagement.Application.Services.Implementations;

public class StoreService : IStoreService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;

    public StoreService(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ApiResult<string>> CreateAsync(StoreCreateDto dto)
    {
        if (dto == null)
            throw new ValidationException("Store Model cannot be null");
        var entity = _mapper.Map<Store>(dto);
        _context.Stores.Add(entity);
        await _context.SaveChangesAsync();
        return ApiResult<string>.Success("Store created successfully");
    }

    public async Task<List<StoreGetDto>> GetAllAsync()
    {
        var entities = await _context.Stores
            // .Include(s => s.Employees)
            // .Include(s => s.InventoryItems)
            .AsNoTracking()
            .ToListAsync();

        return _mapper.Map<List<StoreGetDto>>(entities);
    }

    public async Task<StoreGetDto> GetByIdAsync(long id)
    {
        var entity = await _context.Stores
            // .Include(s => s.Employees)
            // .Include(s => s.InventoryItems)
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
}