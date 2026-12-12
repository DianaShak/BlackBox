using ChatServise.Core.Models;

namespace ChatService.API.Contracts;

public class ChatMemberContracts
{
    public record AddMemberRequest(Guid TargetUserId);

    public record ChangeMemberRoleRequest(MemberRole NewRole);

    public record ChatMemberResponse(
        Guid Id,
        Guid ChatId,
        Guid UserId,
        MemberRole Role,
        DateTimeOffset JoinedAt);
}
