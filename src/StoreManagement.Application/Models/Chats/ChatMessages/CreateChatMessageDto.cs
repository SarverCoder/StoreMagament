namespace StoreManagement.Application.Models.Chats.ChatMessages;

public class CreateChatMessageDto
{
    public string Message { get; set; }
    public bool IsFromUser { get; set; }     // true = User, false = CRM
    public long ChatId { get; set; }
}   