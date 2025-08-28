namespace StoreManagement.Application.Models.Tariffs;

public class TariffHistoryDto
{
    public long TariffId { get; set; }
    public string TariffName { get; set; }
    public decimal PaidAmount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
}