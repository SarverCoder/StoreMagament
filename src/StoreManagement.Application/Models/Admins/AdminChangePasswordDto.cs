namespace StoreManagement.Application.Models.Admins;

public class AdminChangePasswordDto
{
    public string UserName { get; set; }
    public string OldPassword { get; set; }
    public string NewPassword { get; set; }
}       