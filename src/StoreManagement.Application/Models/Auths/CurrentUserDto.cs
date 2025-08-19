using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Auths;

public class CurrentUserDto
{
    public long Id { get; set; }
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public string RoleType { get; set; }
}