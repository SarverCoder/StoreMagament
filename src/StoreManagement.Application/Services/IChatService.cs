using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Chats;
using StoreManagement.Application.Models.Chats.ChatMessages;

namespace StoreManagement.Application.Services;

public interface IChatService
{
    Task<ApiResult<ChatWithMessageDto>> CreateChatAsync(CreateChatDto dto);
    Task<ChatWithMessageDto> GetChatByIdAsync(long id);
    Task<List<ChatDto>> GetChatsByUserIdAsync(long userId);
    Task<List<ChatDto>> GetAllChatsAsync(); 
    Task<ChatMessageDto> AddMessageAsync(CreateChatMessageDto message);
    Task<ChatDto> AssignToAdminAsync(long id, long adminId);
    Task<ChatDto> CloseChatAsync(long chatId);      
}       