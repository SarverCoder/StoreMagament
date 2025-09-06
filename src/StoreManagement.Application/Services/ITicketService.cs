using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Tickets;
using StoreManagement.Application.Models.Tickets.TiketMessages;

namespace StoreManagement.Application.Services;

public interface ITicketService
{
    Task<ApiResult<TicketWithMessageDto>> CreateTicketAsync(CreateTicketDto dto);
    Task<TicketWithMessageDto> GetTicketByIdAsync(long id);
    Task<List<TicketDto>> GetTicketsByStoreIdAsync(long storeId);
    Task<List<TicketDto>> GetAllTicketsAsync(); 
    Task<ApiResult<TicketDto>> CloseTicketAsync(long ticketId);
    Task<TicketDto> AssignToAdminAsync(long id, long adminId);
    Task<TicketMessageDto> AddMessageAsync(CreateTicketMessageDto message);
    Task<List<TicketMessageDto>> GetMessagesByTicketIdAsync(long ticketId);

}