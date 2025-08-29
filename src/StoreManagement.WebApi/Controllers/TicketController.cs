using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Tickets;
using StoreManagement.Application.Models.Tickets.TiketMessages;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TicketController : ControllerBase
{

    private readonly ITicketService _ticketService;

    public TicketController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }


    [HttpPost]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDto dto)
    {
        var result = await _ticketService.CreateTicketAsync(dto);
        return Ok(result); // result -> TicketDto qaytadi
    }


    [HttpPost("/messages")]
    public async Task<IActionResult> AddMessage([FromBody] CreateTicketMessageDto dto)
    {
        var result = await _ticketService.AddMessageAsync(dto);
        return Ok(result); // result -> TicketMessageDto qaytadi
    }

    [HttpPost("close-ticket/{ticketId}")]
    public async Task<IActionResult> CloseTicket(long ticketId)
    {
        return Ok(await _ticketService.CloseTicketAsync(ticketId));
    }

    [HttpPost("assign-admin/{ticketId}")]
    public async Task<IActionResult> AssignToAdmin(long ticketId, long adminId)
    {
        return Ok(await _ticketService.AssignToAdminAsync(ticketId, adminId));
    }

    [HttpGet("{ticketId}")]
    public async Task<IActionResult> GetTicketById(long ticketId)
    {
        var result = await _ticketService.GetTicketByIdAsync(ticketId);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpGet("store/{storeId}")]
    public async Task<IActionResult> GetTicketsByStore(long storeId)
    {
        var result = await _ticketService.GetTicketsByStoreIdAsync(storeId);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTickets()
    {
        return Ok(await _ticketService.GetAllTicketsAsync());
    }

    [HttpGet("messages/{ticketId}")]
    public async Task<IActionResult> GetMessagesByTicketId(long ticketId)
    {
        return Ok(await _ticketService.GetMessagesByTicketIdAsync(ticketId));
    }
}
