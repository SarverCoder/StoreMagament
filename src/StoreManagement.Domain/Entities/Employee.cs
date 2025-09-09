using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class Employee : BaseEntity
{
    public string FullName { get; set; }
    public string UserName { get; set; }
    public string PhoneNumber { get; set; }
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? TokenExpiryTime { get; set; }
    public DateOnly DateOfBirth { get; set; }
    public DateTime HireDate { get; set; } = DateTime.UtcNow;
    public decimal? Salary { get; set; } 
    public decimal? Precent { get; set; }        
    public EmployeeRole EmployeeRole { get; set; }
    public bool IsGlobalAdmin { get; set; } = false;
    public long StoreId { get; set; }
    public Store Store { get; set; }


    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Ticket> Feedbacks { get; set; } = new List<Ticket>();
    public ICollection<SmsHistory> SmsHistories { get; set; } = new List<SmsHistory>();
}

