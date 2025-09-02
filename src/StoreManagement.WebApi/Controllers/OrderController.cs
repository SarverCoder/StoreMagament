using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Orders;
using StoreManagement.Application.Services;
using StoreManagement.Domain.Enums;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
    {
        var result = await _orderService.CreateOrderAsync(dto);

        return Ok(result);
    }

    [HttpGet("store/{storeId}")]
    public async Task<IActionResult> GetAllOrders(long storeId)
    {
        return Ok(await _orderService.GetAllAsync(storeId));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        return Ok(await _orderService.GetOrderByIdAsync(id));
    }

    [HttpGet("by-phone")]
    public async Task<IActionResult> GetByPhoneNumber(string phoneNumber)
    {
        return Ok(await _orderService.GetOrdersByPhoneNumber(phoneNumber));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrderById(long id)
    {
        return Ok(await _orderService.DeleteOrderAsync(id));
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateOrderStatus(long id, OrderStatus status)
    {
        return Ok(await _orderService.UpdateOrderStatus(id, status));
    }

    [HttpPatch("delete/{orderId}")]
    public async Task<IActionResult> SetDeleteStatus(long orderId, bool isDeleted)
    {
        var result = await _orderService.SetDeleteStatusAsync(orderId, isDeleted);
        return Ok(result);
    }   

    [HttpPost("paid/{id}")]
    public async Task<IActionResult> PaidAmountOrderById(long id, decimal amount)
    {
        return Ok(await _orderService.PaidSomeByIdAsync(id, amount));
    }

    [HttpPost("paid-full/{id}")]
    public async Task<IActionResult> PaidOrderById(long id)
    {
        return Ok(await _orderService.PaidFullOrderById(id));
    }
}
