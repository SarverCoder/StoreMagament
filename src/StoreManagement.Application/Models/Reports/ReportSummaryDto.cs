namespace StoreManagement.Application.Models.Reports;

public class ReportSummaryDto
{
    public int TotalOrders { get; set; }
    public decimal TotalRevenues { get; set; }
    public decimal TotalCommissions { get; set; }
    public decimal TotalSalaries { get; set; }
}