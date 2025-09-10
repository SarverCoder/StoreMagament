using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Models.Orders;

public class CreateOrderDto
{
    public long CustomerId { get; set; }
    public long? EmployeeId { get; set; }
    public long StoreId { get; set; }   
    public DateTime? ReadyDate { get; set; }
    public DateTime? OrderDate { get; set; }
    public OrderStatus Status { get; set; }

    public decimal AdvancePayment { get; set; }
    public decimal RemainingAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public bool IsAllowSms { get; set; }
    public decimal OriginalAmount { get; set; }

    public int ReminingDate { get; set; }
    public string Notes { get; set; }


    public List<CreateOrderItemDto> OrderItems { get; set; }
}


public class CreateOrderItemDto
{
    public long ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal SalePrice { get; set; }

}