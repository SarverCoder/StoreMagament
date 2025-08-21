namespace StoreManagement.Application.Models.Dashboards;

public class QuickStatsDto
{
    public int TodayOrders { get; set; }          // Bugungi buyurtmalar
    public int ReadyProducts { get; set; }        // Tayyor (ReadyDate <= now)
    public int Debts { get; set; }                // Qarzli buyurtmalar (RemainingAmount > 0)
    public long InventoryProducts { get; set; }    // Ombordagi mahsulotlar (count)
}