using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Employees;

public class CreateEmployeeDto
{
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public decimal Salary { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public decimal Precent { get; set; }
    public EmployeeStatus EmployeeStatus { get; set; }
    public bool IsGlobalAdmin { get; set; }
    public long StoreId { get; set; }
}