using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models.Smss;
using StoreManagement.Application.Services;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Enums;

namespace StoreManagement.WebApi.BackgroundJob;

public class OrderRemainingService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OrderRemainingService> _logger;
    public OrderRemainingService(IServiceProvider serviceProvider, ILogger<OrderRemainingService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("OrderRemainder service ishga tushdi!");

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var smsService = scope.ServiceProvider.GetRequiredService<ISmsService>();

            var today = DateTime.UtcNow.Date;

            // ✅ Orderlarni olish (ReadyDate va ReminingDate bo‘yicha)
            var orders = await context.Orders
                .Include(o => o.Store)
                .Include(o => o.Customer)
                .Include(x => x.Employee)
                .Where(o => o.ReadyDate.HasValue
                         && !o.IsDeleted
                         && o.Status != OrderStatus.BekorQilindi
                         && o.IsAllowSms
                         && o.ReminingDate > 0
                         && o.ReadyDate.Value.Date.AddDays(-o.ReminingDate) == today)
                .ToListAsync(stoppingToken);

            foreach (var order in orders)
            {
                // ✅ Store adminini topamiz
                var admin = await context.Employees
                    .Where(e => e.StoreId == order.StoreId && e.EmployeeRole == EmployeeRole.Owner)
                    .FirstOrDefaultAsync(stoppingToken);

                if (admin != null && !string.IsNullOrEmpty(order.Employee?.PhoneNumber))
                {
                    var smsDto = new SmsRequest
                    {
                        mobile_phone = order.Employee.PhoneNumber, // ❗ endi sotuvchiga yuboramiz
                        message = $"Hurmatli sotuvchi! Sizning #{order.Id} raqamli buyurtmangiz {order.ReadyDate:dd.MM.yyyy} sanada tayyor bo'ladi. " +
                                  $"Iltimos, buyurtmani o'z vaqtida yetkazib berishga tayyorlaning.",
                        status = SmsStatus.Simple,
                        length = 1
                    };

                    try
                    {
                        await smsService.SendSmsFromStoreAsync(admin.Id, smsDto);
                    }
                    catch (Exception ex)
                    {
                        // ❌ SMS balansi yoki provider xatosi bo‘lsa logga yozib qo‘yamiz
                        Console.WriteLine($"SMS yuborishda xato: OrderId={order.Id}, Error={ex.Message}");
                    }
                }
            }

            // Har kuni soat 00:00 da ishga tushsin (test uchun 1 minut qilib ko‘rish mumkin)
            await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
        }
    }
}