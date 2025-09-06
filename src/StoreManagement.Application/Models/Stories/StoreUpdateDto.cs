using Microsoft.AspNetCore.Http;

namespace StoreManagement.Application.Models.Stories;

public class StoreUpdateDto
{
    public string? StoreName { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Direction { get; set; }
    public bool IsDemo { get; set; }
    public bool IsBlocked { get; set; }
    public string? Email { get; set; }
    public string? Color { get; set; }
    public double? Latitude { get; set; }   // Kenglik (X)
    public double? Longitude { get; set; }  // Uzunlik (Y)
    public int[]? WorkingDays { get; set; }
    public string? WorkingTime { get; set; }
    public string? Guarantee { get; set; }

    public bool? IsDelivery { get; set; }
    public bool? IsReturn { get; set; }
    public int? ReturnDays { get; set; }
    public string? Description { get; set; }


    public IFormFile? LogoPath { get; set; }
        
}