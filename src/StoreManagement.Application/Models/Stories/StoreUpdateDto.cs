namespace StoreManagement.Application.Models.Stories;

public class StoreUpdateDto
{
    public string? StoreName { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public int? StoreEmployeeCount { get; set; }
}