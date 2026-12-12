using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Models;
using Microsoft.AspNetCore.Mvc;
using static ChatService.API.Contracts.MessageContracts;

namespace ChatService.API.Controllers;

[ApiController]
[Route("api/chats/{chatId:guid}/messages")]
public class MessagesController : BaseApiController
{
    private readonly IMessageService _messageService;

    public MessagesController(IMessageService messageService)
    {
        _messageService = messageService;
    }

    [HttpGet]
    public async Task<ActionResult<List<MessageResponse>>> GetByChatId(
        Guid chatId,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 50)
    {
        var messages = await _messageService.GetByChatId(chatId, CurrentUserId, skip, take);
        var response = messages
            .Select(m => new MessageResponse(m.Id, m.ChatId, m.AuthorId, m.Content, m.SentAt))
            .ToList();

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Send(Guid chatId, [FromBody] SendMessageRequest request)
    {
        var (message, error) = Message.Create(
            Guid.NewGuid(),
            chatId,
            CurrentUserId,
            request.Content,
            DateTimeOffset.UtcNow);

        if (!string.IsNullOrWhiteSpace(error))
            return BadRequest(error);

        var messageId = await _messageService.Create(message);
        return Ok(messageId);
    }

    [HttpPut("{messageId:guid}")]
    public async Task<ActionResult<Guid>> Update(
        Guid chatId,
        Guid messageId,
        [FromBody] UpdateMessageRequest request)
    {
        var updatedId = await _messageService.Update(messageId, request.Content, CurrentUserId);
        return Ok(updatedId);
    }

    [HttpDelete("{messageId:guid}")]
    public async Task<ActionResult> Delete(
        Guid chatId,
        Guid messageId)
    {
        await _messageService.Delete(messageId, CurrentUserId);
        return NoContent();
    }
}
