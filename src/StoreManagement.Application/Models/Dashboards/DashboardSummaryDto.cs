namespace StoreManagement.Application.Models.Dashboards;

public class DashboardSummaryDto
{
    public int AllTimeOrders { get; set; }
    public decimal AllTimeRevenue { get; set; }
    public decimal AllTimeCommission { get; set; }
    public decimal AllTimeSalary { get; set; }
}