using AutoMapper;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Hubs;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Tickets;
using StoreManagement.Application.Models.Tickets.TiketMessages;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class TicketService : ITicketService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;
    private readonly IHubContext<TicketHub> _hubContext;

    public TicketService(DatabaseContext context, IMapper mapper, IHubContext<TicketHub> hubContext)
    {
        _context = context;
        _mapper = mapper;
        _hubContext = hubContext;
    }

    public async Task<ApiResult<TicketWithMessageDto>> CreateTicketAsync(CreateTicketDto dto)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(dto.Title))
            return ApiResult<TicketWithMessageDto>.Failure(["Title majburiy maydon"]);

        if (string.IsNullOrWhiteSpace(dto.Message))
            return ApiResult<TicketWithMessageDto>.Failure(["Message majburiy maydon"]);

        // Store mavjudligini tekshirish
        var storeExists = await _context.Stores.AnyAsync(s => s.Id == dto.StoreId);
        if (!storeExists)
            return ApiResult<TicketWithMessageDto>.Failure(["Store topilmadi"]);

        var ticket = _mapper.Map<Ticket>(dto);

        var firstMessage = new TicketMessage()
        {
            Message = dto.Message,
            IsFromStore = true,
            Ticket = ticket
        };

        ticket.Messages.Add(firstMessage);

        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();

        // Load related data for SignalR
        await _context.Entry(ticket)
            .Reference(t => t.Store)
            .LoadAsync();

        var ticketDto = _mapper.Map<TicketWithMessageDto>(ticket);

        // Adminlarga signal yuborish
        await _hubContext.Clients.Group("admins")
            .SendAsync("ticket:new", ticketDto);

        return ApiResult<TicketWithMessageDto>.Success(ticketDto);
    }

    public async Task<TicketWithMessageDto> GetTicketByIdAsync(long id)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Store)
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            throw new NotFoundException("Ticket not found");

        return _mapper.Map<TicketWithMessageDto>(ticket);
    }

    public async Task<List<TicketDto>> GetTicketsByStoreIdAsync(long storeId)
    {
        var tickets = await _context.Tickets
            .Include(t => t.Store)
            .Include(t => t.Messages)
            .Where(t => t.StoreId == storeId)
            .OrderByDescending(t => t.CreateAt)
            .ToListAsync();

        return _mapper.Map<List<TicketDto>>(tickets);
    }

    public async Task<List<TicketDto>> GetAllTicketsAsync()
    {
        var tickets = await _context.Tickets
            .Include(t => t.Store)
            .Include(t => t.Messages)
            .OrderByDescending(t => t.CreateAt)
            .ToListAsync();

        return _mapper.Map<List<TicketDto>>(tickets);
    }

    public async Task<ApiResult<TicketDto>> CloseTicketAsync(long ticketId)
    {
        var ticket = await _context.Tickets
            .Include(x => x.Messages)
            .FirstOrDefaultAsync(x => x.Id == ticketId);

        if (ticket is null)
        {
            throw new NotFoundException("Ticket not found");
        }

        ticket.Status = TicketStatus.Closed;
        ticket.ClosedAt = DateTime.UtcNow;
        ticket.UpdateAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var ticketDto = _mapper.Map<TicketDto>(ticket);

        // Shu ticket groupidagi barcha foydalanuvchilarga
        await _hubContext.Clients.Group($"ticket-{ticket.Id}")
            .SendAsync("ticket:closed", ticketDto);

        // Store va Adminlarga
        await _hubContext.Clients.Group($"store-{ticket.StoreId}")
            .SendAsync("ticket:closed", ticketDto);

        await _hubContext.Clients.Group("admins")
            .SendAsync("ticket:closed", ticketDto);

        return ApiResult<TicketDto>.Success(ticketDto);

    }


    public async Task<TicketDto> AssignToAdminAsync(long id, long adminId)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Store)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            throw new NotFoundException("Ticket not found");

        // Admin mavjudligini tekshirish
        var adminExists = await _context.Admins.AnyAsync(a => a.Id == adminId);
        if (!adminExists)
            throw new NotFoundException("Admin not found");

        ticket.AssignedToId = adminId;
        ticket.Status = TicketStatus.InProgress;
        ticket.AcceptedAt = DateTime.UtcNow;
        ticket.UpdateAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Admin ma'lumotlarini load qilish
        await _context.Entry(ticket)
            .Reference(t => t.AssignedTo)
            .LoadAsync();

        var ticketDto = _mapper.Map<TicketDto>(ticket);

        // Store va Adminlarga signal yuborish
        await _hubContext.Clients.Group($"store-{ticket.StoreId}")
            .SendAsync("ticket:assigned", ticketDto);

        await _hubContext.Clients.Group("admins")
            .SendAsync("ticket:assigned", ticketDto);

        return ticketDto;
    }

    public async Task<TicketMessageDto> AddMessageAsync(CreateTicketMessageDto dto)
    {
        var ticketExists = await _context.Tickets.AnyAsync(t => t.Id == dto.TicketId);
        if (!ticketExists)
            throw new NotFoundException("Ticket not found");

        var message = _mapper.Map<TicketMessage>(dto);
        message.CreateAt = DateTime.UtcNow;

        _context.TicketMessages.Add(message);
        await _context.SaveChangesAsync();

        var messageDto = _mapper.Map<TicketMessageDto>(message);

        // Ticket'ning StoreId'sini olish
        var ticket = await _context.Tickets.FirstAsync(t => t.Id == dto.TicketId);

        // Faqat shu ticket groupiga yuborish
        await _hubContext.Clients.Group($"ticket-{ticket.Id}")
            .SendAsync("ticket:message", messageDto);

        return messageDto;
    }

    public async Task<List<TicketMessageDto>> GetMessagesByTicketIdAsync(long ticketId)
    {
        var messages = await _context.TicketMessages
            .Where(m => m.TicketId == ticketId)
            .OrderBy(m => m.CreateAt)
            .ToListAsync();

        return _mapper.Map<List<TicketMessageDto>>(messages);
    }
}