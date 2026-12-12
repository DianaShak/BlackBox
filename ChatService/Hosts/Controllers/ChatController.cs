using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Models;
using Microsoft.AspNetCore.Mvc;
using static ChatService.API.Contracts.ChatContracts;

namespace ChatService.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ChatController : BaseApiController
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ChatResponse>>> GetAll()
    {
        var chats = await _chatService.GetAllChats();
        var response = chats
            .Select(c => new ChatResponse(c.Id, c.Name, c.OwnerId, c.CreatedAt))
            .ToList();

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateChatRequest request)
    {
        var (chat, error) = Chat.Create(
            Guid.NewGuid(),
            request.Name,
            CurrentUserId, // Берём из X-User-Id
            DateTimeOffset.UtcNow);

        if (!string.IsNullOrWhiteSpace(error))
            return BadRequest(error);

        var chatId = await _chatService.CreateChat(chat);
        return CreatedAtAction(nameof(GetAll), new { id = chatId }, chatId);
    }

    [HttpPut("{chatId:guid}")]
    public async Task<ActionResult<Guid>> Update(Guid chatId, [FromBody] UpdateChatRequest request)
    {
        var (chat, error) = Chat.Create(
            chatId,
            request.Name,
            CurrentUserId,
            DateTimeOffset.UtcNow);

        if (!string.IsNullOrWhiteSpace(error))
            return BadRequest(error);

        var updatedId = await _chatService.UpdateChat(chat, CurrentUserId);
        return Ok(updatedId);
    }

    [HttpDelete("{chatId:guid}")]
    public async Task<ActionResult> Delete(Guid chatId, [FromQuery] Guid userId)
    {
        await _chatService.DeleteChat(chatId, CurrentUserId);
        return NoContent();
    }
}
