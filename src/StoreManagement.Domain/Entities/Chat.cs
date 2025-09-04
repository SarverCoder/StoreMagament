using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class Chat : Auditable
{
    public string Title { get; set; }                // Ticket mavzusi (masalan: "To‘lov ishlamadi")
    public string ServiceType { get; set; }         // Xizmat turi (Texnik / Abonent bo‘limi)
    public long UserId { get; set; }
    public long? AssignedToId { get; set; }
        
    // Qachon qabul qilindi
    public DateTime? AcceptedAt { get; set; }

    // Qachon yopildi
    public DateTime? ClosedAt { get; set; }

    public ChatStatus Status { get; set; } = ChatStatus.Open;

    public User User { get; set; }
    public Admin? AssignedTo { get; set; }
        
    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}