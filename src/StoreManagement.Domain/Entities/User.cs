using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? TokenExpiryTime { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public UserRoleType RoleType { get; set; }

    public ICollection<Order> Orders { get; set; }
}