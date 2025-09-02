using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Orders;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Application.Services;

public interface IOrderService
{
    Task<ApiResult<OrderDto>> CreateOrderAsync(CreateOrderDto dto);
    Task<List<OrderDto>> GetAllAsync(long storeId);
    Task<ApiResult<string>> DeleteOrderAsync(long id);
    Task<ApiResult<string>> UpdateOrderStatus(long id, OrderStatus status);
    Task<OrderDto> GetOrderByIdAsync(long id);
    Task<List<OrderDto>> GetOrdersByPhoneNumber(string phoneNumber);
    Task<ApiResult<string>> SetDeleteStatusAsync(long id, bool isDeleted);
    Task<ApiResult<string>> PaidFullOrderById(long id);
    Task<PaidResponseDto> PaidSomeByIdAsync(long id, decimal paid);
}