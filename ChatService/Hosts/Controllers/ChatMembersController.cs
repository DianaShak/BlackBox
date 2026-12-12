using ChatServise.Core.Abstractions.Service;
using Microsoft.AspNetCore.Mvc;
using static ChatService.API.Contracts.ChatMemberContracts;

namespace ChatService.API.Controllers;

[ApiController]
[Route("api/chats/{chatId:guid}/members")]
public class ChatMembersController : BaseApiController
{
    private readonly IChatMemberService _chatMemberService;

    public ChatMembersController(IChatMemberService chatMemberService)
    {
        _chatMemberService = chatMemberService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ChatMemberResponse>>> GetMembers(Guid chatId)
    {
        var members = await _chatMemberService.GetChatMembers(chatId, CurrentUserId);
        var response = members
            .Select(m => new ChatMemberResponse(m.Id, m.ChatId, m.UserId, m.Role, m.JoinedAt))
            .ToList();

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> AddMember(
        Guid chatId,
        [FromBody] AddMemberRequest request)
    {
        var memberId = await _chatMemberService.AddMember(
            chatId,
            request.TargetUserId,
            CurrentUserId);

        return Ok(memberId);
    }

    [HttpPatch("{targetUserId:guid}/role")]
    public async Task<ActionResult<Guid>> ChangeRole(
        Guid chatId,
        Guid targetUserId,
        [FromBody] ChangeMemberRoleRequest request)
    {
        var updatedId = await _chatMemberService.ChangeRole(
            chatId,
            targetUserId,
            request.NewRole,
            CurrentUserId);

        return Ok(updatedId);
    }

    [HttpDelete("{targetUserId:guid}")]
    public async Task<ActionResult> RemoveMember(
        Guid chatId,
        Guid targetUserId)
    {
        await _chatMemberService.RemoveMember(chatId, targetUserId, CurrentUserId);
        return NoContent();
    }
}
