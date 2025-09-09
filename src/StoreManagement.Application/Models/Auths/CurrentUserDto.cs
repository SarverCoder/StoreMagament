using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Auths;

public class CurrentEmployeeDto
{
    public long Id { get; set; }
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public EmployeeRole RoleType { get; set; }
    public decimal? Salary { get; set; }
    public decimal? Precent { get; set; }
    public bool IsGlobalAdmin { get; set; }
    public long StoreId { get; set; }
    public DateTime CreatedAt { get; set; } 
}