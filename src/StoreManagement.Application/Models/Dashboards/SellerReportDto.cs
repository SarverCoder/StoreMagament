namespace StoreManagement.Application.Models.Dashboards;

public class SellerReportDto
{ 
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal Commission { get; set; }
}