using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Users;

public class CurrentUserDto
{
    public long Id { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; }
    public UserRole UserRole { get; set; }
    public bool IsActive { get; set; }
}