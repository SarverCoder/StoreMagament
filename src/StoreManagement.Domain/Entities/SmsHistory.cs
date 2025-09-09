using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class SmsHistory : Auditable
{
    public long StoreId { get; set; }
    public Store Store { get; set; }

    public long EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public List<string> RecipientPhone { get; set; }
    public SmsStatus SmsType { get; set; }
    public decimal Cost { get; set; } // Simple uchun 1 SMS, Expensive uchun 2 SMS
    public string? Status { get; set; }  
    public string? ExternalSmsId { get; set; } // Tashqi SMS provider dan kelgan ID
    public string? ErrorMessage { get; set; } // Xatolik bo'lsa
}