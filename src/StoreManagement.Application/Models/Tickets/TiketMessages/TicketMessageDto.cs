namespace StoreManagement.Application.Models.Tickets.TiketMessages;

public class TicketMessageDto
{
    public long Id { get; set; }
    public string Message { get; set; }
    public bool IsFromStore { get; set; }
    public long TicketId { get; set; }
    public DateTime CreateAt { get; set; }
}   