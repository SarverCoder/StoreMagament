using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Smss;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class SmsService : ISmsService
{
    private readonly DatabaseContext _context;

    public SmsService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<ApiResult<string>> BuySmsAsync(long storeId, BuySmsDto dto)
    {
        // ✅ Validation
        if (dto.SmsCount < 100)
            throw new ValidationException("Minimal 100 ta SMS sotib olish mumkin.");

        if (dto.Price <= 0)
            throw new ValidationException("Narx noto‘g‘ri kiritilgan.");

        // ✅ Store tekshirish
        var store = await _context.Stores.FirstOrDefaultAsync(s => s.Id == storeId);
        if (store == null)
            throw new NotFoundException($"Store topilmadi. ID: {storeId}");

        // ✅ Balans yetarlimi
        if (store.Balance < dto.Price)
            throw new BusinessRuleException("Balans yetarli emas, avval to‘ldiring.");


        // Balansdan pul yechish va sms qo‘shish
        store.Balance -= dto.Price;
        store.RemainingPaidSms += dto.SmsCount;

        // Purchase tarixini yozish
        var purchase = new SmsPurchase
        {
            StoreId = storeId,
            SmsCount = dto.SmsCount,
            TotalPrice = dto.Price
        };

        await _context.SmsPurchases.AddAsync(purchase);
        _context.Stores.Update(store);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success($"{dto.SmsCount} ta SMS muvaffaqiyatli sotib olindi.");
    }

    public async Task<List<SmsPurchaseDto>> GetPurchaseHistoryAsync(long storeId)
    {
        var store = await _context.Stores
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == storeId);

        if (store == null)
            throw new NotFoundException($"Store topilmadi. ID: {storeId}");

        var purchases = await _context.SmsPurchases
            .Where(p => p.StoreId == storeId)
            .OrderByDescending(p => p.CreateAt)
            .AsNoTracking()
            .Select(p => new SmsPurchaseDto
            {
                Id = p.Id,
                SmsCount = p.SmsCount,
                TotalPrice = p.TotalPrice,
                CreateAt = p.CreateAt
            })
            .ToListAsync();

        return purchases;
    }
}   