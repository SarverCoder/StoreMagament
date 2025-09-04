using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Chats;
using StoreManagement.Application.Models.Chats.ChatMessages;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class ChatService : IChatService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;

    public ChatService(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ApiResult<ChatWithMessageDto>> CreateChatAsync(CreateChatDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return ApiResult<ChatWithMessageDto>.Failure(["Title majburiy maydon"]);

        if (string.IsNullOrWhiteSpace(dto.Message))
            return ApiResult<ChatWithMessageDto>.Failure(["Message majburiy maydon"]);

        // Store mavjudligini tekshirish
        var storeExists = await _context.Users.AnyAsync(s => s.Id == dto.UserId);
        if (!storeExists)
            return ApiResult<ChatWithMessageDto>.Failure(["User topilmadi"]);

        var chat = _mapper.Map<Chat>(dto);

        var firstMessage = new ChatMessage
        {
            Message = dto.Message,
            IsFromUser = true,  // chunki chatni user boshlayapti
            Chat = chat
        };

        chat.Messages.Add(firstMessage);

        await _context.AddAsync(chat);
        await _context.SaveChangesAsync();

        var result = _mapper.Map<ChatWithMessageDto>(chat);

        return ApiResult<ChatWithMessageDto>.Success(result);

    }

    public async Task<ChatWithMessageDto> GetChatByIdAsync(long id)
    {
        var chat = await _context.Chats
            .Include(x => x.User)
            .Include(x => x.Messages)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (chat is null)
        {
            throw new NotFoundException("Chat not found");
        }

        return _mapper.Map<ChatWithMessageDto>(chat);
    }

    public async Task<List<ChatDto>> GetChatsByUserIdAsync(long userId)
    {
        var chats = await _context.Chats
            .Include(x => x.User)
            .Where(x => x.UserId == userId)
            .OrderByDescending(t => t.CreateAt)
            .ToListAsync();

        return _mapper.Map<List<ChatDto>>(chats);

    }

    public async Task<List<ChatDto>> GetAllChatsAsync()
    {
        var chats =await _context.Chats.ToListAsync();

        return _mapper.Map<List<ChatDto>>(chats);
    }

    public async Task<ChatMessageDto> AddMessageAsync(CreateChatMessageDto message)
    {
        var existingChat = await _context.Chats.AnyAsync(x => x.Id == message.ChatId);

        if (!existingChat)
        {
            throw new NotFoundException("Chat not found");
        }

        var messageModel = _mapper.Map<ChatMessage>(message);

        await _context.AddAsync(messageModel);
        await _context.SaveChangesAsync();

        var messageDto = _mapper.Map<ChatMessageDto>(messageModel);

        return messageDto;
    }

    public async Task<ChatDto> AssignToAdminAsync(long id, long adminId)
    {
        var chat = await _context.Chats
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (chat is null)
        {
            throw new NotFoundException("Chat not found");
        }

        var adminExists = await _context.Admins.AnyAsync(a => a.Id == adminId);

        if (!adminExists)
        {
            throw new NotFoundException("Admin not found");
        }

        chat.AssignedToId = adminId;
        chat.Status = ChatStatus.InProgress;
        chat.AcceptedAt = DateTime.UtcNow;
        chat.UpdateAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<ChatDto>(chat);

    }

    public async Task<ChatDto> CloseChatAsync(long chatId)
    {
        var chat = await _context.Chats
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == chatId);

        if (chat is null)
        {
            throw new NotFoundException("Chat not found");
        }

        chat.Status = ChatStatus.Closed;
        chat.ClosedAt = DateTime.UtcNow;
        chat.UpdateAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<ChatDto>(chat);

    }
}