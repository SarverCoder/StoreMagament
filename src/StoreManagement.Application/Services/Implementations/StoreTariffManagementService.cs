
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StoreManagement.Application.Helpers.SmsProvider;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.Services.Implementations;

public class StoreTariffManagementService : IStoreTariffManagementService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<StoreTariffManagementService> _logger;

    public StoreTariffManagementService(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<StoreTariffManagementService> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    // Hangfire job method - har kuni soat 00:00 da ishga tushadi
    [DisableConcurrentExecution(timeoutInSeconds: 10 * 60)] // 10 daqiqalik timeout
    public async Task ProcessStoreTariffsDaily()
    {
        _logger.LogInformation("Hangfire job: Store tariff processing started at {Time}", DateTime.Now);

        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var smsService = scope.ServiceProvider.GetRequiredService<ISmsProvider>();

            await CheckAndProcessStoreTariffs(context, smsService);

            _logger.LogInformation("Hangfire job: Store tariff processing completed successfully at {Time}", DateTime.Now);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Hangfire job: Error occurred while processing store tariffs");
            throw; // Hangfire uchun exception ni qayta tashlash
        }
    }

    private async Task CheckAndProcessStoreTariffs(DatabaseContext context, ISmsProvider smsService)
    {
        var currentDate = DateTime.UtcNow;
        var threeDaysLater = currentDate.AddDays(3);

        // Aktiv tariflarni olish
        var activeStoreTariffs = await context.StoreTariffs
            .Include(st => st.Store)
            .ThenInclude(s => s.Employees)
            .Include(st => st.Tariff)
            .Where(st => st.IsActive && !st.Store.IsBlocked)
            .AsSplitQuery()
            .ToListAsync();

        if (!activeStoreTariffs.Any())
        {
            _logger.LogInformation("No active store tariffs found for processing");
            return; // ⚡ hech qanday tarif bo'lmasa, metoddan chiqib ketadi
        }

        _logger.LogInformation("Processing {Count} active store tariffs", activeStoreTariffs.Count);

        foreach (var storeTariff in activeStoreTariffs)
        {
            // 1. Tarif tugashiga 3 kun qolganda SMS yuborish
            if (storeTariff.EndDate.Date == threeDaysLater.Date)
            {
                await SendTariffExpiryReminder(context, smsService, storeTariff);
            }

            // 2. Tarif muddati o'tgan bo'lsa
            if (storeTariff.EndDate < currentDate)
            {
                await HandleExpiredTariff(context, smsService, storeTariff);
            }
        }

        await context.SaveChangesAsync();
    }

    private async Task SendTariffExpiryReminder(
        DatabaseContext context,
        ISmsProvider smsService,
        StoreTariff storeTariff)
    {
        try
        {
            var globalOwner = await context.Employees
                .Where(x => x.IsGlobalAdmin && x.StoreId == storeTariff.StoreId)
                .FirstOrDefaultAsync();

            var phoneNumber = globalOwner?.PhoneNumber;

            if (string.IsNullOrEmpty(phoneNumber))
            {
                _logger.LogWarning("Store {StoreId} has no phone number for tariff expiry notification",
                    storeTariff.StoreId);
                return;
            }

            var message = $"Hurmatli {globalOwner?.FullName}! Sizning \"{storeTariff.Store.StoreName}\" " +
                          $"do'koningiz uchun oylik to'lov muddati {storeTariff.EndDate:dd.MM.yyyy} " +
                          $"sanada tugaydi. Xizmatlar uzluksiz davom etishi uchun, " +
                          $"iltimos, hisobingizda mablag' yetarli ekanligiga ishonch hosil qiling.";

            var smsResult = await smsService.SendSmsAsync(phoneNumber, message);

            _logger.LogInformation("Tariff expiry reminder sent to store {StoreId}", storeTariff.StoreId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send tariff expiry reminder for store {StoreId}",
                           storeTariff.StoreId);
        }
    }

    private async Task HandleExpiredTariff(DatabaseContext context, ISmsProvider smsService, StoreTariff storeTariff)
    {
        try
        {
            // Tarifni nofaol qilish
            storeTariff.IsActive = false;

            var store = storeTariff.Store;
            var tariff = storeTariff.Tariff;

            // Balansdan tarif narxini yechish
            if (store.Balance >= tariff.Price)
            {
                // Balansdan yechish
                store.Balance -= tariff.Price;

                // Yangi tarif muddatini boshlash
                var newStoreTariff = new StoreTariff
                {
                    StoreId = store.Id,
                    TariffId = tariff.Id,
                    StartDate = DateTime.UtcNow,
                    EndDate = DateTime.UtcNow.AddDays(tariff.DurationDate),
                    IsActive = true,
                    PaidAmount = tariff.Price
                };
                context.StoreTariffs.Add(newStoreTariff);

                // Bepul SMS larni qo'shish
                store.RemainingFreeSms += tariff.IncludeSmsCount;

                _logger.LogInformation("Auto-renewed tariff for store {StoreId}, remaining balance: {Balance}",
                                     store.Id, store.Balance);

                // Muvaffaqiyatli yangilanganini SMS orqali xabar berish
                await SendTariffRenewalNotification(context, smsService, store, tariff, true);
            }
            else
            {
                // Balans yetarli emas - do'konni bloklash
                store.IsBlocked = true;

                _logger.LogWarning("Blocked store {StoreId} due to insufficient balance for tariff renewal. " +
                                 "Required: {Required}, Available: {Available}",
                                 store.Id, tariff.Price, store.Balance);

                // Bloklanganligi haqida SMS yuborish
                await SendTariffRenewalNotification(context, smsService, store, tariff, false);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to handle expired tariff for store {StoreId}",
                           storeTariff.StoreId);
        }
    }

    private async Task SendTariffRenewalNotification(
        DatabaseContext context,
        ISmsProvider smsService,
        Store store,
        Tariff tariff,
        bool isSuccess)
    {
        try
        {
            var phoneNumber = store.PhoneNumber;

            var globalAdmin = await context.Employees
                .Where(x => x.IsGlobalAdmin && x.StoreId == store.Id)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(phoneNumber))
            {
                _logger.LogWarning("No phone number found for store {StoreId}", store.Id);
                return;
            }

            string message;
            string messageType;

            if (isSuccess)
            {
                message =
                    $"Hurmatli {globalAdmin?.FullName}! Sizning balansingizdan " +
                    $"business.mebelim.uz obunasi uchun {tariff.Price:N0} so'm muvaffaqiyatli yechildi.";

                messageType = "TARIFF_AUTO_RENEWED";
            }
            else
            {
                message = $"Hurmatli {globalAdmin?.FullName}! Sizning balansingizda mablag' " +
                          "yetarli bo'lmagani sababli hisobingiz vaqtincha bloklandi. " +
                          "CRM tizimidan foydalanishni davom ettirish uchun, iltimos, " +
                          "balansni to'ldiring yoki obunani qaytadan xarid qiling.";

                messageType = "STORE_BLOCKED_INSUFFICIENT_BALANCE";
            }

            var smsResult = await smsService.SendSmsAsync(phoneNumber, message);

            _logger.LogInformation("Tariff renewal notification sent to store {StoreId}, Type: {MessageType}",
                                 store.Id, messageType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send tariff renewal notification for store {StoreId}", store.Id);
        }
    }
}