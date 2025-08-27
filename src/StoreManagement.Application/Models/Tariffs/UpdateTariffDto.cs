namespace StoreManagement.Application.Models.Tariffs;

public class UpdateTariffDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int DurationDate { get; set; }
    public int IncludeSmsCount { get; set; }
    public bool IsActive { get; set; }
}