namespace ChatServise.Core.Models;

public class ChatMember
{
    public static (ChatMember, string error) Create(Guid id, Guid chatId, Guid userId, MemberRole role, DateTimeOffset joinedAt)
    {
        var error = string.Empty;

        var chatMember = new ChatMember(id, chatId, userId, role, joinedAt);

        return (chatMember, error);
    }

    private ChatMember(Guid id, Guid chatId, Guid userId, MemberRole role, DateTimeOffset joinedAt)
    {
        Id = id;
        ChatId = chatId;
        UserId = userId;
        Role = role;
        JoinedAt = joinedAt;
    }

    public Guid Id { get; set; }

    public Guid ChatId { get; set; }

    public Guid UserId { get; set; }

    public MemberRole Role { get; set; }

    public DateTimeOffset JoinedAt { get; set; }
}
