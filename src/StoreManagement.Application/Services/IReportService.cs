using StoreManagement.Application.Models.Reports;

namespace StoreManagement.Application.Services;

public interface IReportService
{
    Task<ReportSummaryDto> MonthlySummaryAsync(long storeId, int year, int month);
    Task<List<ReportSellerDto>> MonthlySellerAsync(long storeId, int year, int month);
}