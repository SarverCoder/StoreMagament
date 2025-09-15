using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models.Reports;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Services.Implementations;

public class ReportService : IReportService
{
    private readonly DatabaseContext _context;

    public ReportService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<ReportSummaryDto> MonthlySummaryAsync(long storeId, int year, int month)
    {
        // Oyning boshlanish va tugash sanasi
        var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1);


        // Buyurtmalarni filtrlaymiz
        var ordersQuery = _context.Orders
            .Include(x => x.Employee)
            .Where(o => o.OrderDate >= startDate 
                        && o.OrderDate < endDate
                        && o.StoreId == storeId
                        && o.IsDeleted != true 
                        && o.Status != OrderStatus.BekorQilindi);


        // Bazada hisoblash
        var ordersData = await ordersQuery
            .Select(o => new
            {
                o.TotalAmount,
                Salary = o.Employee != null ? o.Employee.Salary ?? 0 : 0,
                Percent = o.Employee != null ? o.Employee.Precent ?? 0 : 0,
                o.EmployeeId
            })
            .ToListAsync();

        if (!ordersData.Any())
        {
            return new ReportSummaryDto
            {
                TotalOrders = 0,
                TotalRevenues = 0,
                TotalCommissions = 0,
                TotalSalaries = 0
            };
        }

        var totalOrders = ordersData.Count;
        var totalRevenues = ordersData.Sum(x => x.TotalAmount);
        var totalCommissions = ordersData.Sum(x => x.TotalAmount * (x.Percent / 100m));

        // 🔑 Maosh faqat unique employee uchun bitta marta olinadi
        var totalSalariesOnly = ordersData
            .Where(x => x.EmployeeId != null)
            .GroupBy(x => x.EmployeeId)
            .Sum(g => g.First().Salary);

        // Umumiy maosh = maosh + komissiya
        var totalSalaries = totalSalariesOnly + totalCommissions;

        return new ReportSummaryDto
        {
            TotalOrders = totalOrders,
            TotalRevenues = totalRevenues,
            TotalCommissions = totalCommissions,
            TotalSalaries = totalSalaries
        };

    }

    public async Task<List<ReportSellerDto>> MonthlySellerAsync(long storeId, int year, int month)
    {
        var startDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = startDate.AddMonths(1);



        // Sotuvchilar va ularning oylik ma'lumotlarini olish
        var sellerReports = await _context.Employees
            .Where(x => x.StoreId == storeId)
            // yoki kerakli role
            .Select(u => new
            {
                User = u,
                CompletedOrders = u.Orders
                    .Where(o => o.OrderDate >= startDate 
                                && o.OrderDate < endDate
                                && o.IsDeleted != true 
                                && o.Status != OrderStatus.BekorQilindi)
                    .ToList()
            })
            .ToListAsync();

        var result = new List<ReportSellerDto>();

        foreach (var seller in sellerReports)
        {
            var totalRevenue = seller.CompletedOrders.Sum(o => o.TotalAmount);
            var commissionPercent = seller.User.Precent ?? 0; // default 5%
            var commission = totalRevenue * (commissionPercent / 100);
            var baseSalary = seller.User.Salary ?? 0;

            result.Add(new ReportSellerDto
            {
                FullName = seller.User.FullName,
                PhoneNumber = seller.User.PhoneNumber,
                OrderCount = seller.CompletedOrders.Count,
                TotalRevenue = totalRevenue,
                Commission = commission,
                BaseSalary = baseSalary,
                TotalSalary = baseSalary + commission
            });
        }

        // Daromad bo'yicha tartiblash
        return result.OrderByDescending(r => r.TotalRevenue).ToList();
    }
}