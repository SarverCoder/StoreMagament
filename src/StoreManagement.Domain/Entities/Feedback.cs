using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Feedback : Auditable
{
    public string Message { get; set; }


    public long EmployeeId { get; set; }
    public Employee Employee { get; set; }

}