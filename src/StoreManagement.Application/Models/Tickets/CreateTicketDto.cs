namespace StoreManagement.Application.Models.Tickets;

public class CreateTicketDto
{
    public string Title { get; set; }
    public string Message { get; set; }
    public string ServiceType { get; set; }
    public long StoreId { get; set; }
}