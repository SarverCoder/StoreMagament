namespace StoreManagement.Application.Models.Orders;

public class CreateOrderResponseDto
{
    public long Id { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime ReadyDate { get; set; }
    public string SellerFullName { get; set; }
    public string Status { get; set; }
    public string CustomerName { get; set; }
    public string CustomerPhone { get; set; }
    public bool IsAllowSms { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OriginalAmount { get; set; }
    public decimal AdvancePayment { get; set; }
    public decimal RemainingAmount { get; set; }
    public string Notes { get; set; }
    public List<CreateOrderItemResponseDto> CreateOrderItemResponseDtos { get; set; }
}

public class CreateOrderItemResponseDto
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductCategory { get; set; }
    public string BrandName { get; set; }
    public string ProductSize { get; set; }
    public decimal SellPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SalePrice { get; set; }


}