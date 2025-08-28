namespace StoreManagement.Application.Models.Tariffs;

public class CurrentTariffDto
{
    public long TariffId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int DurationDate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

}