namespace StoreManagement.Application.Models.Conversations;

public class ConversationDto
{
    public long Id { get; set; }    
    public long StoreId { get; set; }
    public long UserId { get; set; }
    public long? ProductId { get; set; }
    public DateTime CreateAt { get; set; }  
}