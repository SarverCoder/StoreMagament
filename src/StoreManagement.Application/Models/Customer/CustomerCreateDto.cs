using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Customer;

public class CustomerCreateDto
{
    public string? Name { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
}