using StoreManagement.Application.Models;
using StoreManagement.Application.Models.Conversations;
using StoreManagement.Application.Models.Conversations.ConversationMessages;

namespace StoreManagement.Application.Services;

public interface IConversationService
{
    Task<ApiResult<ConversationWithMessageDto>> CreateConversationAsync(CreateConversationDto dto);
    Task<ConversationWithMessageDto> GetConversationById(long id);
    Task<ConversationMessageDto> AddMessageAsync(CreateConversationMessageDto message);
    Task<List<ConversationDto>> GetAllConversationsAsync();
    Task<List<ConversationDto>> GetConversationsByUserIdAsync(long userId);
    Task<List<ConversationDto>> GetConversationsByStoreIdAsync(long storeId);
}