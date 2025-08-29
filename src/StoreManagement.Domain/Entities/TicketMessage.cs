using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class TicketMessage : Auditable
{
    public string Message { get; set; }
    public bool IsFromStore { get; set; }     // true = store, false = CRM

    public long TicketId { get; set; }  
    public Ticket Ticket { get; set; }
}