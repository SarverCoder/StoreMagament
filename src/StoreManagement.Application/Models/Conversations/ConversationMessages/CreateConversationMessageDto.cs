namespace StoreManagement.Application.Models.Conversations.ConversationMessages;

public class CreateConversationMessageDto
{
    public string? Message { get; set; }
    public bool IsFromStore { get; set; }
    public long ConversationId { get; set; }
}