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

    public async Task<ApiResult<string>> CreateTicketAsync(CreateTicketDto dto)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(dto.Title))
            return ApiResult<string>.Failure(["Title majburiy maydon"]);

        if (string.IsNullOrWhiteSpace(dto.Message))
            return ApiResult<string>.Failure(["Message majburiy maydon"]);

        // Store mavjudligini tekshirish
        var storeExists = await _context.Stores.AnyAsync(s => s.Id == dto.StoreId);
        if (!storeExists)
            return ApiResult<string>.Failure(["Store topilmadi"]);

        var ticket = _mapper.Map<Ticket>(dto);

        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();

        // Load related data for SignalR
        await _context.Entry(ticket)
            .Reference(t => t.Store)
            .LoadAsync();

        var ticketDto = _mapper.Map<TicketDto>(ticket);

        // Real-time notification adminlarga
        await _hubContext.Clients.Group("Admins")
            .SendAsync("NewTicket", ticketDto);

        return ApiResult<string>.Success($"Ticket muvaffaqiyatli yaratildi. ID: {ticket.Id}");
    }

    public async Task<TicketDto> GetTicketByIdAsync(long id)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Store)
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            throw new NotFoundException("Ticket not found");

        return _mapper.Map<TicketDto>(ticket);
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

        // Real-time xabar yuborish
        await _hubContext.Clients.Group($"Store_{ticket.StoreId}")
            .SendAsync("TicketClosed", ticketDto);

        await _hubContext.Clients.Group("Admins")
            .SendAsync("TicketClosed", ticketDto);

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

        // Real-time notification
        await _hubContext.Clients.Group($"Store_{ticket.StoreId}")
            .SendAsync("TicketAssigned", ticketDto);

        await _hubContext.Clients.Group("Admins")
            .SendAsync("TicketAssigned", ticketDto);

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

        // Real-time xabar yuborish faqat shu ticket groupiga
        await _hubContext.Clients.Group($"ticket-{ticket.Id}")
            .SendAsync("ReceiveTicketMessage", messageDto);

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