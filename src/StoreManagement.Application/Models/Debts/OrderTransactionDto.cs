namespace StoreManagement.Application.Models.Debts;

public class OrderTransactionDto
{
    public long Id { get; set; }               // Transaction Id
    public long OrderId { get; set; }          // Qaysi orderga tegishli
    public string? CustomerName { get; set; }   // Mijozning ismi
    public decimal Amount { get; set; }        // To'langan summa
    public string Description { get; set; }    // Izoh (masalan: "Qisman to‘lov", "To‘liq yopildi")
    public DateTime PaymentDate { get; set; }  // Qachon to‘langan
}