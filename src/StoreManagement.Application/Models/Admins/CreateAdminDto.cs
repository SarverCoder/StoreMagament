using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Admins;

public class CreateAdminDto
{
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public AdminRole AdminRole { get; set; }
}   