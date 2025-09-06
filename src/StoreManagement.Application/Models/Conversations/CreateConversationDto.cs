namespace StoreManagement.Application.Models.Conversations;

public class CreateConversationDto
{
    public long StoreId { get; set; }
    public long UserId { get; set; }
    public long? ProductId { get; set; }
    public string Message { get; set; }

}   