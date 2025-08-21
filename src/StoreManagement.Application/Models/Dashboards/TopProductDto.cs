namespace StoreManagement.Application.Models.Dashboards;

public class TopProductDto
{
    public long ProductId { get; set; }
    public string? ProductName { get; set; } = default!;
    public int SoldCount { get; set; }             // 45 ta sotildi
    public decimal TotalSales { get; set; }        // 382_500_000 so'm
}