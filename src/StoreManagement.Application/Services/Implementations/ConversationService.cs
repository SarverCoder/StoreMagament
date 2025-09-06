using AutoMapper;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Conversations;
using StoreManagement.Application.Models.Conversations.ConversationMessages;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class ConversationService : IConversationService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;

    public ConversationService(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ApiResult<ConversationWithMessageDto>> CreateConversationAsync(CreateConversationDto dto)
    {
        // ✅ User mavjudligini tekshirish
        var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
        if (!userExists)
            return ApiResult<ConversationWithMessageDto>.Failure(["User topilmadi"]);

        // ✅ Store mavjudligini tekshirish
        var storeExists = await _context.Stores.AnyAsync(s => s.Id == dto.StoreId);
        if (!storeExists)
            return ApiResult<ConversationWithMessageDto>.Failure(["Store topilmadi"]);

        // ✅ Conversation yaratish
        var conversation = _mapper.Map<Conversation>(dto);

        // ✅ Birinchi xabar
        var firstMessage = new ConversationMessage
        {
            Message = dto.Message,
            IsFromStore = false, // chunki user boshlayapti
            Conversation = conversation
        };

        conversation.Messages.Add(firstMessage);

        await _context.AddAsync(conversation);
        await _context.SaveChangesAsync();

        var result = _mapper.Map<ConversationWithMessageDto>(conversation);

        return ApiResult<ConversationWithMessageDto>.Success(result);
    }

    public async Task<ConversationWithMessageDto> GetConversationById(long id)
    {
        var conversation = await _context.Conversations
            .Include(x => x.Messages)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (conversation is null)
        {
            throw new NotFoundException("Conversation not found");
        }

        return _mapper.Map<ConversationWithMessageDto>(conversation);
    }

    public async Task<ConversationMessageDto> AddMessageAsync(CreateConversationMessageDto message)
    {
        var existingConversation = await _context.Conversations.AnyAsync(x => x.Id == message.ConversationId);

        if (!existingConversation)
        {
            throw new NotFoundException("Conversation not found");
        }

        var conversationMessage = _mapper.Map<ConversationMessage>(message);

        await _context.AddAsync(conversationMessage);
        await _context.SaveChangesAsync();

        var messageDto = _mapper.Map<ConversationMessageDto>(conversationMessage);

        return messageDto;
    }

    public async Task<List<ConversationDto>> GetAllConversationsAsync()
    {
        var conversations = await _context.Conversations
            .OrderByDescending(c => c.CreateAt)
            .ToListAsync();

        return _mapper.Map<List<ConversationDto>>(conversations);
    }

    public async Task<List<ConversationDto>> GetConversationsByUserIdAsync(long userId)
    {
        var conversations = await _context.Conversations
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreateAt)
            .ToListAsync();

        return _mapper.Map<List<ConversationDto>>(conversations);
    }

    public async Task<List<ConversationDto>> GetConversationsByStoreIdAsync(long storeId)
    {
        var conversations = await _context.Conversations
            .Where(c => c.StoreId == storeId)
            .OrderByDescending(c => c.CreateAt)
            .ToListAsync();

        return _mapper.Map<List<ConversationDto>>(conversations);
    }
}