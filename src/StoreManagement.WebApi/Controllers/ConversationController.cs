using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Conversations;
using StoreManagement.Application.Models.Conversations.ConversationMessages;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ConversationController : ControllerBase
{
    private readonly IConversationService _conversationService;

    public ConversationController(IConversationService conversationService)
    {
        _conversationService = conversationService;
    }


    [HttpPost]
    public async Task<IActionResult> CreateConversation(CreateConversationDto dto)
    {
        var result = await _conversationService.CreateConversationAsync(dto);

        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);

    }

    [HttpPost("message")]
    public async Task<IActionResult> MessageConversation(CreateConversationMessageDto dto)
    {
        return Ok(await _conversationService.AddMessageAsync(dto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetConversationById(long id)
    {
        return Ok(await _conversationService.GetConversationById(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllConversations()
    {
        return Ok(await _conversationService.GetAllConversationsAsync());
    }

    [HttpGet("users/{userId}")]
    public async Task<IActionResult> GetAllConversationsByUserId(long userId)
    {
        return Ok(await _conversationService.GetConversationsByUserIdAsync(userId));
    }

    [HttpGet("store/{storeId}")]
    public async Task<IActionResult> GetAllConversationsByStoreId(long storeId)
    {
        return Ok(await _conversationService.GetConversationsByStoreIdAsync(storeId));
    }

    
}
