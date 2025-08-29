using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class Ticket : Auditable
{

    public string Title { get; set; }                // Ticket mavzusi (masalan: "To‘lov ishlamadi")
    public string Message { get; set; }              // Asosiy murojaat matni
    public string ServiceType { get; set; }         // Xizmat turi (Texnik / Abonent bo‘limi)
    public long StoreId { get; set; }
    public long? AssignedToId { get; set; }


    // Qachon qabul qilindi
    public DateTime? AcceptedAt { get; set; }

    // Qachon yopildi
    public DateTime? ClosedAt { get; set; }



    public TicketStatus Status { get; set; } = TicketStatus.Open;   




    public Store Store { get; set; }
    public Admin? AssignedTo { get; set; }
    public ICollection<TicketMessage> Messages { get; set; } = new List<TicketMessage>();
}