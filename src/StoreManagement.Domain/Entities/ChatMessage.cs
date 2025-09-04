using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class ChatMessage : Auditable    
{
    public string Message { get; set; }
    public bool IsFromUser { get; set; }     // true = User, false = CRM

    public long ChatId { get; set; }
    public Chat Chat { get; set; }
}   