using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Conversation : Auditable
{
    // Qaysi do‘konga oid chat
    public long StoreId { get; set; }
    public Store Store { get; set; }

    // Qaysi mijoz (user) bilan
    public long UserId { get; set; }
    public User User { get; set; }

    // Agar chat aniq bir mahsulotga bog‘liq bo‘lsa
    public long? ProductId { get; set; }
    public Product? Product { get; set; }

    // Chatdagi barcha xabarlar
    public ICollection<ConversationMessage> Messages { get; set; } = new List<ConversationMessage>();
}