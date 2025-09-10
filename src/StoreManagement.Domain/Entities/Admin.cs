using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class Admin : Auditable
{
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }
    public string? PhotoPath { get; set; }
    public AdminRole AdminRole { get; set; }
    public bool IsActive { get; set; } = true;  
    public ICollection<Store> Stores { get; set; }  = new List<Store>();
}