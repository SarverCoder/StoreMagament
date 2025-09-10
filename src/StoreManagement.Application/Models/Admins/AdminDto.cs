using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Admins;

public class AdminDto
{
    public long Id { get; set; }    
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public string? PhotoPath { get; set; }
    public int CountStore { get; set; } 
    public AdminRole AdminRole { get; set; }
}