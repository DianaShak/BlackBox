using ChatService.DataAccess.Entities;
using ChatServise.Core.Models;

namespace ChatService.DataAccess.Mappers;

public static class ChatMemberMapper
{
    public static ChatMember MapFromModel(ChatMemberEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var (member, error) = ChatMember.Create(
            entity.Id,
            entity.ChatId,
            entity.UserId,
            entity.Role,
            entity.JoinedAt);

        if (!string.IsNullOrWhiteSpace(error))
            throw new InvalidOperationException(error);

        return member;
    }

    public static ChatMemberEntity MapToModel(ChatMember member)
    {
        ArgumentNullException.ThrowIfNull(member);

        return new ChatMemberEntity
        {
            Id = member.Id,
            ChatId = member.ChatId,
            UserId = member.UserId,
            Role = member.Role,
            JoinedAt = member.JoinedAt
            // Свойство Chat оставляем null — EF Core свяжет сущность по внешнему ключу ChatId
        };
    }
}
