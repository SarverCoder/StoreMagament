using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models.Dashboards;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;


namespace StoreManagement.Application.Services.Implementations;

public class DashboardService : IDashboardService
{
    private readonly DatabaseContext _context;

    public DashboardService(DatabaseContext context)
    {
        _context = context;
    }


    public async Task<DashboardSummaryDto> GetSummaryAsync(long storeId)
    {

        var existingStore = await _context.Stores.AnyAsync(x => x.Id == storeId);

        if (!existingStore)
        {
            throw new NotFoundException("Store not found");
        }


        var validOrders = _context.Orders
            .Where(x =>x.StoreId == storeId && !x.IsDeleted && x.Status != OrderStatus.BekorQilindi);

        int allOrders = await validOrders.CountAsync();
        decimal allRevenue = await validOrders.SumAsync(o => (decimal?)o.AdvancePayment) ?? 0m;
        decimal allCom = await validOrders
            .Where(o => o.EmployeeId != null)
            .SumAsync(o => (decimal?)(o.TotalAmount * ((o.Employee.Precent ?? 0) / 100m))) ?? 0m;

        // (EmployeeId, Year, Month) bo‘yicha unique kombinatsiyalar
        var activeEmployeeMonths = await validOrders
            .Where(o => o.EmployeeId != null)
            .Select(o => new
            {
                o.EmployeeId,
                Year = o.OrderDate.Year,
                Month = o.OrderDate.Month
            })
            .Distinct()
            .ToListAsync();

        // Har bir noyob (EmployeeId, Month, Year) uchun salary qo‘shamiz
        decimal salary = 0m;
        foreach (var group in activeEmployeeMonths.GroupBy(x => x.EmployeeId))
        {
            var employee = await _context.Employees
                .Where(u => u.Id == group.Key)
                .Select(u => new { u.Salary })
                .FirstOrDefaultAsync();

            if (employee?.Salary != null)
            {
                salary += employee.Salary.Value * group.Count(); // nechta oyda order qilgan bo‘lsa, shuncha oy uchun maosh
            }
        }

        var allSalary = allCom + salary;

        return new DashboardSummaryDto()
        {
            AllTimeOrders = allOrders,
            AllTimeRevenue = allRevenue,
            AllTimeCommission = allCom,
            AllTimeSalary = allSalary
        };
    }

    public async Task<List<TopProductDto>> GetTopProductsAsync(long storeId, int limit = 5, string language = "uz")
    {
        if (language != "uz" && language != "ru")
            throw new ValidationException("uz yoki ru kiriting");

        if (limit <= 0)
            throw new ValidationException("Limit xato kiritildi");

        var query = _context.Products
            .Where(x => x.StoreId == storeId )
            .Include(x => x.OrderItems)
            .Include(x => x.Translations)
            .AsSplitQuery().AsNoTracking().AsQueryable();

        var result = await query
            .Select(p => new TopProductDto
            {
                ProductId = p.Id,
                ProductName = p.Translations
                    .Where(t => t.Language == language)
                    .Select(t => t.ProductName)
                    .FirstOrDefault() ?? p.ProductBrandName,                 // fallback
                SoldCount = p.OrderItems.Where(oi => !oi.Order.IsDeleted && oi.Order.Status != OrderStatus.BekorQilindi).Sum(oi => (int?)oi.Quantity) ?? 0,
                TotalSales = p.OrderItems.Where(oi => !oi.Order.IsDeleted && oi.Order.Status != OrderStatus.BekorQilindi).Sum(oi => (decimal?)(oi.SalePrice)) ?? 0m
            })
            .OrderByDescending(x => x.SoldCount)
            .ThenByDescending(x => x.TotalSales)
            .Take(limit)
            .ToListAsync();

        return result;
    }

    public async Task<QuickStatsDto> GetQuickStatsAsync(long storeId, DateTime? nowUtc = null)
    {
        // Asia/Tashkent (UTC+5) bo'yicha "bugungi kun" chegaralari
        var nowU = nowUtc ?? DateTime.Now;
        var nowLocal = nowU.AddHours(5);

        var todayStartLocal = new DateTime(nowLocal.Year, nowLocal.Month, nowLocal.Day, 0, 0, 0);
        var tomorrowStartLocal = todayStartLocal.AddDays(1);

        var todayStartUtc = DateTime.SpecifyKind(todayStartLocal.AddHours(-5), DateTimeKind.Utc);
        var tomorrowStartUtc = DateTime.SpecifyKind(tomorrowStartLocal.AddHours(-5), DateTimeKind.Utc);

        // Parallel so'rovlar
        var todayOrders = await _context.Orders.AsNoTracking()
            .Where(o => o.OrderDate >= todayStartUtc && o.OrderDate < tomorrowStartUtc && o.StoreId == storeId && o.IsDeleted != true && o.Status != OrderStatus.BekorQilindi)
            .CountAsync();

        var readyProducts = await _context.Orders.AsNoTracking()
            .Where(o =>o.StoreId == storeId && o.Status == OrderStatus.YetkazilishgaTayyor && o.IsDeleted != true)
            .CountAsync();

        var debts = await _context.Orders.AsNoTracking()
            .Where(o => o.StoreId == storeId && o.RemainingAmount > 0 && o.IsDeleted != true)
            .CountAsync();

        var inventoryProducts = await _context.Products.AsNoTracking()
            .Where(x => x.Situation == true && x.StoreId == storeId)
            .SumAsync(x => x.ProductCount);

        return new QuickStatsDto
        {
            TodayOrders = todayOrders,
            ReadyProducts = readyProducts,
            Debts = debts,
            InventoryProducts = inventoryProducts
        };
    }

    public async Task<LastActivityDto> GetLastActivityAsync(long storeId, OrderStatus status)
    {
        if ((int)status > 6 || (int)status <= 0)
            throw new ValidationException("Status 1 va 5 dan oralig'ida bo'lishi kerak");


        var order = await _context.Orders
            .Where(o => o.Status == status && o.StoreId == storeId && o.IsDeleted != true && o.Status != OrderStatus.BekorQilindi)
            .OrderByDescending(o => o.OrderDate)
            .Include(o => o.Customer)
            .FirstOrDefaultAsync();

       


        return new LastActivityDto()
        {
            CustomerName = order?.Customer.CustomerName,
            OrderDate = order?.UpdatedAt

        };
    }

    public async Task<List<SellerReportDto>> GetTopSellersAsync(long storeId)
    {
        var result = await _context.Orders
            .Include(o => o.Employee) // sotuvchi ma'lumotlari
            .Where(o => o.EmployeeId != null && o.StoreId == storeId && o.IsDeleted != true && o.Status != OrderStatus.BekorQilindi) // faqat sotuvchili buyurtmalar
            .GroupBy(o => new
            {
                o.Employee!.Id,
                o.Employee.FullName,
                o.Employee.PhoneNumber,
                o.Employee.Precent
            })
            .Select(g => new SellerReportDto
            {
                FullName = g.Key.FullName,
                PhoneNumber = g.Key.PhoneNumber,
                OrderCount = g.Count(), // jami buyurtmalar soni
                TotalRevenue = g.Sum(o => o.TotalAmount),
                Commission = g.Key.Precent.HasValue
                    ? g.Sum(o => o.TotalAmount) * (g.Key.Precent. Value / 100)
                    : 0
            })
            .OrderByDescending(x => x.OrderCount) // buyurt ma soni bo‘yicha tartiblash
            .Take(3) // top 3
            .ToListAsync();



        return result;
    }
}