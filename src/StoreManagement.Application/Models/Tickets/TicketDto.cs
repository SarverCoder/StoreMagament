using StoreManagement.Application.Models.Tickets.TiketMessages;

namespace StoreManagement.Application.Models.Tickets;

public class TicketDto
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    public string ServiceType { get; set; }
    public long StoreId { get; set; }
    public long? AssignedToId { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string Status { get; set; }

    public List<TicketMessageDto> TicketMessages { get; set; }
}