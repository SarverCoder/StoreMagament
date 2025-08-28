using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Tariff : Auditable
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int DurationDate { get; set; }
    public int IncludeSmsCount { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<StoreTariff> StoreTariffs { get; set; } = new List<StoreTariff>();
}