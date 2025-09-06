namespace StoreManagement.Application.Models.Stories;

public class StoreGetDto
{
    public long Id { get; set; }
    public string StoreName { get; set; } = default!;
    public string Address { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string? Direction { get; set; }
    public bool IsBranch { get; set; }
    public bool IsDemo { get; set; }
    public bool IsBlocked { get; set; }
    public string? LogoPath { get; set; }
    public string? Color { get; set; }
    public long? AdminId { get; set; }
    public long? BaseStoreId { get; set; }

    public int[]? WorkingDays { get; set; }
    public string? WorkingTime { get; set; }
    public string? Guarantee { get; set; }

    public bool? IsDelivery { get; set; }
    public bool? IsReturn { get; set; }
    public int? ReturnDays { get; set; }
    public string? Description { get; set; }


    public double? Latitude { get; set; }   // Kenglik (X)
    public double? Longitude { get; set; }  // Uzunlik (Y)

    public DateTime CreateAt { get; set; } 

}