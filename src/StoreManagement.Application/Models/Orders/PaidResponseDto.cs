namespace StoreManagement.Application.Models.Orders;

public class PaidResponseDto
{
    public long OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal AdvancePayment { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OriginalAmount { get; set; }
    public decimal RemainingAmount { get; set; }
}