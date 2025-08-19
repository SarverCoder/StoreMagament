namespace StoreManagement.Application.Models.Stories;

public class StoreGetDto
{
    public long Id { get; set; }
    public string StoreName { get; set; } = default!;
    public string Address { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string? Email { get; set; }
    public int StoreEmployeeCount { get; set; }
}