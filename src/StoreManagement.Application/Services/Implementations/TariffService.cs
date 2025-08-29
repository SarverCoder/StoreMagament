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


    public async Task<ApiResult<string>> AssignTariffAsync(long storeId, long tariffId)
    {
        var store = await _context.Stores.FindAsync(storeId);
        var tariff = await _context.Tariffs.FindAsync(tariffId);

        if (store == null || tariff == null)
            throw new NotFoundException("Store yoki Tariff topilmadi");

        if (store.Balance < tariff.Price)
            throw new ValidationException("Balansda mablag' yetarli emas");

        // oldingi aktiv tarifni tugatish
        var activeTariff = _context.StoreTariffs
            .FirstOrDefault(x => x.StoreId == storeId && x.IsActive);

        if (activeTariff != null)
        {
            activeTariff.IsActive = false;
            activeTariff.EndDate = DateTime.UtcNow;
        }

        // balansdan yechib olish
        store.Balance -= tariff.Price;
        store.IsBlocked = false;

        // yangi tarif tarixini yozish
        var newHistory = new StoreTariff
        {
            StoreId = storeId,
            TariffId = tariffId,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(tariff.DurationDate),
            IsActive = true,
            PaidAmount = tariff.Price
        };

        await _context.StoreTariffs.AddAsync(newHistory);

        // SMS balansini yangilash
        store.RemainingFreeSms = tariff.IncludeSmsCount;

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Tariff olindi");
    }

    public async Task<CurrentTariffDto?> GetCurrentTariffAsync(long storeId)
    {
        var history = await _context.StoreTariffs
            .Where(x => x.StoreId == storeId && x.IsActive)
            .Include(x => x.Tariff)
            .FirstOrDefaultAsync();

        if (history == null)
            return null;

        return new CurrentTariffDto
        {
            TariffId = history.TariffId,
            Name = history.Tariff.Name,
            Price = history.Tariff.Price,
            DurationDate = history.Tariff.DurationDate,
            StartDate = history.StartDate,
            EndDate = history.EndDate
        };
    }

    public async Task<List<TariffHistoryDto>> GetTariffHistoryAsync(long storeId)
    {
        var histories = await _context.StoreTariffs
            .Where(x => x.StoreId == storeId)
            .Include(x => x.Tariff)
            .OrderByDescending(x => x.StartDate)
            .ToListAsync();

        return histories.Select(h => new TariffHistoryDto
        {
            TariffId = h.TariffId,
            TariffName = h.Tariff.Name,
            PaidAmount = h.PaidAmount,
            StartDate = h.StartDate,
            EndDate = h.EndDate,
            IsActive = h.IsActive
        }).ToList();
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
        var tariff = await _context.Tariffs.Include(x =>x.StoreTariffs).ToListAsync();

        var res = _mapper.Map<List<TariffDto>>(tariff);

        return res;
    }

    public async Task<TariffDto> GetTariffByIdAsync(long id)
    {
        var tariff = await _context.Tariffs.Include(x => x.StoreTariffs).FirstOrDefaultAsync(x => x.Id == id);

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