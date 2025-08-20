using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Employees;

public class UpdateEmployeeDto
{
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public decimal Salary { get; set; }
    public decimal Precent { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public EmployeeStatus EmployeeStatus { get; set; }

}