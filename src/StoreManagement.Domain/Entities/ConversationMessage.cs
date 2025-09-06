using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class ConversationMessage : BaseEntity   
{
    public long ConversationId { get; set; }
    public Conversation Conversation { get; set; }

    public string Message { get; set; } = string.Empty;

    // Qaysi taraf yozdi (true = store/admin, false = customer)
    public bool IsFromStore { get; set; }

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}