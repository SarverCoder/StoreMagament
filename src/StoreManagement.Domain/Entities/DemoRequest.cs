using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class DemoRequest : Auditable
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public string CompanyName { get; set; }
    public string Direction { get; set; }
    public DemoStatus DemoStatus { get; set; } = DemoStatus.Yangi;
    public DateTime CreateAt { get; set; }
        
}   