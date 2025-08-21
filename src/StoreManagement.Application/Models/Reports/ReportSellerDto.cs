namespace StoreManagement.Application.Models.Reports;

public class ReportSellerDto
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal Commission { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal TotalSalary { get; set; }
}