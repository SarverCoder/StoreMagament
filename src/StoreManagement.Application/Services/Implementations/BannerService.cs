using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Banners;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class BannerService : IBannerService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    public BannerService(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }


    public async Task<ApiResult<string>> BuyBannerAsync(long storeId, BuyBannerDto dto)
    {
        var store = await _context.Stores
            .FirstOrDefaultAsync(s => s.Id == storeId);

        if (dto.Price < 1000)
            throw new ValidationException("minimum amount 1000");

        if (store == null)
            throw new NotFoundException("Store not found!");

        if (store.Balance < dto.Price)
            throw new ValidationException("Balans yetarli emas!");

        if (store.LogoPath == null)
            throw new ValidationException("Logo not found");

        // Banner yaratish
        var banner = new Banner
        {
            StoreId = storeId,
            Store = store,
            ImagePath = store.LogoPath, // vaqtincha yoki dto orqali kelishi mumkin
            Day = dto.Day,
            Price = dto.Price,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(dto.Day),
            IsActive = true,
            Description = store.Description,
            StoreName = store.StoreName,
            Address = store.Address
        };

        // Store balansidan kamaytirish
        store.Balance -= dto.Price;

        // Balans tranzaksiyasi logi
        _context.BalanceTransactions.Add(new BalanceTransaction
        {
            StoreId = storeId,
            Amount = -dto.Price,
            Description = $"Banner sotib olindi ({dto.Day} kun)",
            Status = TransactionStatus.Success,
            PaymentMethod = PaymentMethod.Withdraw
        });

        await _context.Banners.AddAsync(banner);

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Banner Created Successfully");
        
    }

    public async Task<List<BannerDto>> GetAllBannersAsync()
    {
        return await _context.Banners
            .AsNoTracking()
            .ProjectTo<BannerDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<BannerDto> GetBannerByIdAsync(long id)
    {
        var banner = await _context.Banners
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (banner == null)
            throw new NotFoundException("Banner topilmadi!");

        return _mapper.Map<BannerDto>(banner);
    }

    public async Task<ApiResult<string>> DeleteBannerAsync(long id)
    {
        var banner = await _context.Banners.FirstOrDefaultAsync(b => b.Id == id);
        if (banner == null)
            throw new NotFoundException("Banner not found");

        _context.Banners.Remove(banner);
        await _context.SaveChangesAsync();

        return  ApiResult<string>.Success( "Banner successfully deleted!");
    }
}