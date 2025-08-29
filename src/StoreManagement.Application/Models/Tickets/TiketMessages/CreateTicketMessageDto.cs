namespace StoreManagement.Application.Models.Tickets.TiketMessages;

public class CreateTicketMessageDto
{
    public string Message { get; set; }
    public bool IsFromStore { get; set; }     // true = store, false = CRM
    public long TicketId { get; set; }
}