using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.DemoRequests;

public class DemoRequestDto
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string CompanyName { get; set; }
    public string Direction { get; set; }
    public DemoStatus DemoStatus { get; set; } 
}