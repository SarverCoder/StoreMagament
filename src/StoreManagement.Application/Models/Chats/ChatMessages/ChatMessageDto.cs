namespace StoreManagement.Application.Models.Chats.ChatMessages;

public class ChatMessageDto
{
    public long Id { get; set; }
    public string Message { get; set; }
    public bool IsFromUser { get; set; }
    public long ChatId { get; set; }
    public DateTime CreateAt { get; set; }
}   