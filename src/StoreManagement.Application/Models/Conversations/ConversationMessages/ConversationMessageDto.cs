namespace StoreManagement.Application.Models.Conversations.ConversationMessages;

public class ConversationMessageDto
{
    public long Id { get; set; }    
    public long ConversationId { get; set; }
    public string? Message { get; set; } 
    public bool IsFromStore { get; set; }
    public DateTime SentAt { get; set; }
}