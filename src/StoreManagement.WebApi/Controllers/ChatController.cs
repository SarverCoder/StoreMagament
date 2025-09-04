using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Chats;
using StoreManagement.Application.Models.Chats.ChatMessages;
using StoreManagement.Application.Services;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }


    [HttpPost]
    public async Task<IActionResult> CreateChat(CreateChatDto dto)
    {
        var result = await _chatService.CreateChatAsync(dto);

        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("assign-admin/{chatId}")]
    public async Task<IActionResult> AssignToAdmin(long chatId, long adminId)
    {
        return Ok(await _chatService.AssignToAdminAsync(chatId, adminId));  
    }

    [HttpPost("close-chat/{chatId}")]
    public async Task<IActionResult> CloseChat(long chatId)
    {
        return Ok(await _chatService.CloseChatAsync(chatId));
    }

    [HttpPost("message")]
    public async Task<IActionResult> MessageChat(CreateChatMessageDto message)
    {
        return Ok(await _chatService.AddMessageAsync(message));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetChatById(long id)
    {
        return Ok(await _chatService.GetChatByIdAsync(id));
    }


    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetChatsByUserId(long userId)
    {
        return Ok(await _chatService.GetChatsByUserIdAsync(userId));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllChats()
    {
        return Ok(await _chatService.GetAllChatsAsync());
    }

}
