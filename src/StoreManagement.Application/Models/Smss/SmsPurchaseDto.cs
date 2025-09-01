namespace StoreManagement.Application.Models.Smss;

public class SmsPurchaseDto
{
    public long Id { get; set; }
    public int SmsCount { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreateAt { get; set; }
}   