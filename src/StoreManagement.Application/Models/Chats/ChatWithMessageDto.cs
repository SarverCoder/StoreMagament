using StoreManagement.Application.Models.Chats.ChatMessages;

namespace StoreManagement.Application.Models.Chats;

public class ChatWithMessageDto
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string ServiceType { get; set; }
    public long UserId { get; set; }
    public long? AssignedToId { get; set; } 
    public DateTime CreateAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string Status { get; set; }

    public List<ChatMessageDto> ChatMessages { get; set; }
}