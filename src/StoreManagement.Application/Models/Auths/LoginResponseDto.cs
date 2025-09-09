using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Auths;

public class LoginResponseDto
{
    public long Id { get; set; }
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public long StoreId { get; set; }
    public EmployeeRole RoleType { get; set; }
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }

}