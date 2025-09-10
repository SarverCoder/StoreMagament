using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Admins;

public class CurrentAdminDto
{
    public long Id { get; set; }
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public string? PhotoPath { get; set; }
    public AdminRole AdminRole { get; set; }
    public bool IsActive { get; set; } 
}