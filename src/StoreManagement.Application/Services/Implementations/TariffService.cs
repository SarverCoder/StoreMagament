using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Tariffs;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class TariffService : ITariffService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;

    public TariffService(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }


    public async Task<ApiResult<string>> CreateTariffAsync(CreateTariffDto dto)
    {
        var tariff = _mapper.Map<Tariff>(dto);

        await _context.Tariffs.AddAsync(tariff);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Tariff successfully created");
    }

    public async Task<List<TariffDto>> GetTariffListAsync()
    {
        var tariff = await _context.Tariffs.ToListAsync();

        var res = _mapper.Map<List<TariffDto>>(tariff);

        return res;
    }

    public async Task<TariffDto> GetTariffByIdAsync(long id)
    {
        var tariff = await _context.Tariffs.FirstOrDefaultAsync(x => x.Id == id);

        if (tariff is null)
        {
            throw new NotFoundException("Tariff not found");
        }

        return _mapper.Map<TariffDto>(tariff);

    }

    public async Task<ApiResult<string>> UpdateTariffAsync(long id, UpdateTariffDto dto)
    {
        var tariff = await _context.Tariffs.FirstOrDefaultAsync(x => x.Id == id);

        if (tariff is null)
        {
            throw new NotFoundException("Tariff not found");
        }

        _mapper.Map(dto, tariff);

        await _context.SaveChangesAsync();
        
        return ApiResult<string>.Success("Tariff updated");

    }

    public async Task<ApiResult<string>> DeleteTariffAsync(long id)
    {
        var tariff = await _context.Tariffs.FirstOrDefaultAsync(x => x.Id == id);

        if (tariff is null)
        {
            throw new NotFoundException("Tariff not found");
        }

        _context.Remove(tariff);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Tariff deleted");
    }
}