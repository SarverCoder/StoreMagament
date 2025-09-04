namespace StoreManagement.Application.Models.Chats;

public class CreateChatDto
{
    public string Title { get; set; }                // Ticket mavzusi (masalan: "To‘lov ishlamadi")
    public string ServiceType { get; set; }         // Xizmat turi (Texnik / Abonent bo‘limi)
    public string Message { get; set; }
    public long UserId { get; set; }
}