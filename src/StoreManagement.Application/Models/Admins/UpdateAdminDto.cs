namespace StoreManagement.Application.Models.Admins;

public class UpdateAdminDto
{
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public bool IsActive { get; set; }  
}