using StoreManagement.Application.Models.Conversations.ConversationMessages;

namespace StoreManagement.Application.Models.Conversations;

public class ConversationWithMessageDto
{
    public long Id { get; set; }    
    public long StoreId { get; set; }
    public long UserId { get; set; }
    public long? ProductId { get; set; }
    public DateTime CreateAt { get; set; }  
    public List<ConversationMessageDto> ConversationMessages { get; set; }
}