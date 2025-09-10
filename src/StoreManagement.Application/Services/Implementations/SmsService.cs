using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Helpers.SmsProvider;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.SmsHistories;
using StoreManagement.Application.Models.Smss;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class SmsService : ISmsService
{
    private readonly DatabaseContext _context;
    private readonly ISmsProvider _smsProvider;

    public SmsService(DatabaseContext context, ISmsProvider smsProvider)
    {
        _context = context;
        _smsProvider = smsProvider;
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

    public async Task<ApiResult<string>> SendSmsFromStoreAsync(long userId, SmsRequest dto)
    {
        // ✅ Employee va Store tekshirish
        var employee = await _context.Employees
            .Include(e => e.Store)
            .FirstOrDefaultAsync(e => e.Id == userId);

        if (employee == null)
            throw new NotFoundException($"Employee topilmadi. ID: {userId}");

        var store = employee.Store;
        if (store == null)
            throw new BusinessRuleException("Employee do'konga tegishli emas.");


        // ✅ Kerakli SMS soni (statusga qarab)
        int requiredSmsCount = (dto.status == SmsStatus.Simple ? 1 : 3) * dto.length;

        // ✅ Jami mavjud SMSlar
        int totalAvailableSms = store.RemainingFreeSms + store.RemainingPaidSms;
        if (totalAvailableSms < requiredSmsCount)
        {

            throw new BusinessRuleException(
                $"SMS balansi yetarli emas. Kerak: {requiredSmsCount}, Mavjud: {totalAvailableSms}");
        }

        // ✅ Provider orqali yuborish
        var response = await _smsProvider.SendSmsAsync(dto.mobile_phone, dto.message);

        await Task.Delay(TimeSpan.FromSeconds(2));

        var smsStatus = await _smsProvider.GetSmsStatusAsync(response.id);

        if (smsStatus.status != "success" && smsStatus.data.status != "DELIVERED")
        {

            // ❌ Provider xatosi bo‘lsa, tarixga yozamiz
            var failedHistory = new SmsHistory
            {
                StoreId = store.Id,
                EmployeeId = employee.Id,
                RecipientPhone = new List<string> { dto.mobile_phone },
                SmsType = dto.status,
                Cost = requiredSmsCount, // sening hisoblash logikang bo‘yicha
                Status = smsStatus.data?.status ?? "FAILED",
                ExternalSmsId = response.id,
                ErrorMessage = "SMS yuborishda xatolik yuz berdi"
            };

            await _context.SmsHistories.AddAsync(failedHistory);
            await _context.SaveChangesAsync();


            throw new ServiceUnavailableException("SMS provider xatosi: javob muvaffaqiyatsiz.");
        }

        // ✅ Avval bepul SMSlardan yechish
        if (store.RemainingFreeSms >= requiredSmsCount)
        {
            store.RemainingFreeSms -= requiredSmsCount;
        }
        else
        {
            int fromFree = store.RemainingFreeSms;
            int fromPaid = requiredSmsCount - fromFree;

            store.RemainingFreeSms = 0;
            store.RemainingPaidSms -= fromPaid;
        }

        // ✅ History yozish
        var history = new SmsHistory
        {
            StoreId = store.Id,
            EmployeeId = employee.Id,
            RecipientPhone = new List<string> { dto.mobile_phone },
            SmsType = dto.status,
            Cost = requiredSmsCount, // oddiy = 1, qimmat = 2
            Status = smsStatus.data.status,
            ExternalSmsId = response.id,
            ErrorMessage = null
        };

        await _context.SmsHistories.AddAsync(history);


        // ✅ DB ni yangilash
        _context.Stores.Update(store);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success(history.Status);

    }

    public async Task<ApiResult<string>> SendBatchSmsFromStoreAsync(long userId, SmsBatchRequestDto dto)
    {
        // ✅ Employee va Store tekshirish
        var employee = await _context.Employees
            .Include(e => e.Store)
            .FirstOrDefaultAsync(e => e.Id == userId);

        if (employee == null)
            throw new NotFoundException($"Employee topilmadi. ID: {userId}");

        var store = employee.Store;
        if (store == null)
            throw new BusinessRuleException("Employee do'konga tegishli emas.");

        // ✅ Har bir SMS uchun kerakli son
        int requiredSmsCountPerMessage = (dto.status == SmsStatus.Simple ? 1 : 3) * dto.length;
        int totalRequired = dto.messages.Count * requiredSmsCountPerMessage;

        // ✅ Jami mavjud SMSlar
        int totalAvailableSms = store.RemainingFreeSms + store.RemainingPaidSms;
        if (totalAvailableSms < totalRequired)
        {
            throw new BusinessRuleException(
                $"SMS balansi yetarli emas. Kerak: {totalRequired}, Mavjud: {totalAvailableSms}");
        }

        // ✅ Batch yuborish
        var response = await _smsProvider.SendSmsBatchAsync(dto.messages);

        await Task.Delay(TimeSpan.FromSeconds(2));
        // ✅ Batch statusini olish (request_id orqali)
        var smsStatus = await _smsProvider.GetSmsStatusAsync(response.id);

        string finalStatus = smsStatus?.data?.status ?? "FAILED";

        // ✅ Balansni kamaytirish
        if (store.RemainingFreeSms >= totalRequired)
        {
            store.RemainingFreeSms -= totalRequired;
        }
        else
        {
            int fromFree = store.RemainingFreeSms;
            int fromPaid = totalRequired - fromFree;

            store.RemainingFreeSms = 0;
            store.RemainingPaidSms -= fromPaid;
        }

        // ✅ History faqat bitta yoziladi (batch uchun umumiy)
        var history = new SmsHistory
        {
            StoreId = store.Id,
            EmployeeId = employee.Id,
            RecipientPhone = dto.messages.Select(m => m.to).ToList(), // hammasini saqlash
            SmsType = dto.status,
            Cost = totalRequired,
            Status = finalStatus,
            ExternalSmsId = response.id,  // umumiy batch ID
            ErrorMessage = finalStatus == "DELIVERED" ? null : "Batch yuborishda xatolik yuz berdi"
        };

        await _context.SmsHistories.AddAsync(history);

        // ✅ DB yangilash
        _context.Stores.Update(store);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success(history.Status);

    }

    public async Task<List<SmsHistoryDto>> GetSmsHistoryByStoreIdAsync(long storeId)
    {
        var histories = await _context.SmsHistories
            .Include(x => x.Employee)
            .Where(h => h.StoreId == storeId)
            .OrderByDescending(h => h.CreateAt)
            .Select(h => new SmsHistoryDto
            {
                Id = h.Id,
                StoreId = h.StoreId,
                EmployeeId = h.EmployeeId,
                EmployeeName = h.Employee.FullName,
                RecipientPhone = h.RecipientPhone,
                SmsType = h.SmsType,
                Cost = h.Cost,
                Status = h.Status,
                ExternalSmsId = h.ExternalSmsId,
                ErrorMessage = h.ErrorMessage,
                CreateAt = h.CreateAt
            })
            .ToListAsync();

        return histories;
    }
}   