using ChatService.API.Contracts;
using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace ChatService.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ChatsResponse>>> GetChats()
    {
        var chats = await _chatService.GetAllChats();
        var response = chats.Select(c => new ChatsResponse(c.Id, c.Name, c.OwnerId, c.CreatedAt, c.ChatMembers, c.Messages));
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateChat([FromBody] ChatsRequest request)
    {
        var (chat, error) = Chat.Create(Guid.NewGuid(), request.Name, request.OwnerId, request.CreatedAt, request.ChatMembers, request.Messages);

        if (!string.IsNullOrWhiteSpace(error))
        {
            return BadRequest(error);
        }

        var newChatId = await _chatService.CreateChat(chat);

        return Ok(newChatId);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Guid>> UpdateChat(Guid chatId, [FromBody] ChatsRequest request)
    {
        var chat = Chat.Create(
            chatId,
            request.Name,
            request.OwnerId,
            request.CreatedAt,
            request.ChatMembers,
            request.Messages).Item1;

        var chatIdUpdated = await _chatService.UpdateChat(chat);

        return Ok(chatIdUpdated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Guid>> DeleteChat(Guid chatId, Guid currentUserId)
    {
        var id = await _chatService.DeleteChat(chatId, currentUserId);

        return Ok(id);
    }
}
