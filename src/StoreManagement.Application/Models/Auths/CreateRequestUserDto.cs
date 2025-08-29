using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Auths;

public class CreateRequestUserDto
{
    public string PhoneNumber { get; set; }
    public string UserName { get; set; }
    public string? FullName { get; set; }
    public string Address { get; set; }
    public string Password { get; set; }
    public bool IsGlobalAdmin { get; set; }
    public long StoreId { get; set; }   
    public DateOnly DateOfBirth { get; set; }
    public EmployeeRole EmployeeStatus { get; set; }
}