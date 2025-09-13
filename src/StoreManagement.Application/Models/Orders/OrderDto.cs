namespace StoreManagement.Application.Models.Orders;
public class OrderDto
{
    public long Id { get; set; }
    public string CustomerFullName { get; set; } // Alisher Karimov
    public string CustomerPhoneNumber { get; set; }
    public decimal TotalAmount { get; set; } // 8_500_000
    public decimal OriginalAmount { get; set; }
    public decimal DiscountAmount { get; set; } // 0
    public decimal AdvancePayment { get; set; } // 5_000_000
    public decimal RemainingAmount { get; set; }
    public bool IsAllowSms { get; set; }
    public int ReminingDate { get; set; }
    public string Notes { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime ReadyDate { get; set; } // Tayyor bo'lish sanasi
    public string Status { get; set; } // Ishlab chiqarishda
    public string SellerFullName { get; set; } // Furqat Yusupov
    public List<OrderProductDto> Products { get; set; } = new();
}

public class OrderProductDto
{
    public long ProductId { get; set; }
    public int Quantity { get; set; } // 1
    public decimal Discount { get; set; }
}