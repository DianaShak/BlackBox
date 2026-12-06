using ChatServise.Core.Models;

namespace ChatService.DataAccess.Entities;

public class ChatMemberEntity
{
    public Guid Id { get; set; }

    public Guid ChatId { get; set; }
    public virtual ChatEntity? Chat { get; set; } // Навигационное св-во.

    public Guid UserId { get; set; }

    public MemberRole Role { get; set; }

    public DateTimeOffset JoinedAt { get; set; }
}
