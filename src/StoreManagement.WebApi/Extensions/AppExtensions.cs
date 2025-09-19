using Hangfire;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Extensions;

public static class AppExtensions
{
    public static void ConfigureHangfireJobs(this IApplicationBuilder app)
    {
        // Har kuni soat 09:00 da ishlaydi
        RecurringJob.AddOrUpdate<IStoreTariffManagementService>(
            "store-tariff-daily-check",
            service => service.ProcessStoreTariffsDaily(),
            "00 9 * * *", 
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tashkent")
            });
    }
}