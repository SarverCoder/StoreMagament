using Microsoft.EntityFrameworkCore;
using StoreManagement.DataAccess.Persistence;

namespace StoreManagement.WebApi.BackgroundJob;

public class HangfireStoreTariffJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<HangfireStoreTariffJob>  _logger;

    public HangfireStoreTariffJob(IServiceScopeFactory scopeFactory, ILogger<HangfireStoreTariffJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task CheckExpiredTariffs()
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        var currentDate = DateTime.UtcNow;

        // Tarifi tugagan magazinlarni topish va bloklash
        var expiredStoresQuery = context.Stores
            .Include(s => s.StoreTariffs)
            .Where(s => !s.IsBlocked && !s.IsDemo &&
                        !s.StoreTariffs.Any(st => st.IsActive && st.EndDate > currentDate));

        var expiredStores = await expiredStoresQuery.ToListAsync();

        if (expiredStores.Any())
        {
            foreach (var store in expiredStores)
            {
                store.IsBlocked = true;
                store.UpdateAt = currentDate;
            }

            await context.SaveChangesAsync();

            _logger.LogInformation(
                "Hangfire job: {Count} ta magazin bloklandi",
                expiredStores.Count);
        }
    }
}