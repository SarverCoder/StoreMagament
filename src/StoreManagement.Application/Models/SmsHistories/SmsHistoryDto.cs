using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.SmsHistories;

public class SmsHistoryDto
{
    public long Id { get; set; }    
    public long StoreId { get; set; }
    public long EmployeeId { get; set; }
    public string EmployeeName { get; set; }
    public List<string> RecipientPhone { get; set; }
    public SmsStatus SmsType { get; set; }
    public decimal Cost { get; set; }   
    public string? Status { get; set; }
    public string? ExternalSmsId { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreateAt { get; set; }
}