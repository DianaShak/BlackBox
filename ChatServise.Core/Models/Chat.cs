namespace ChatServise.Core.Models;

public class Chat
{
    public const int MAX_NAME_LENGTH = 250;
    public static (Chat, string error) Create(Guid id, string name, Guid ownerId, DateTimeOffset createdAt, ICollection<ChatMember>? chatMembers = null, ICollection<Message>? messages = null)
    {
        var error = string.Empty;

        // TODO VS валидация.
        if (string.IsNullOrWhiteSpace(name))
        {
            error = $"Chat name can't be empty.";
        }

        var chat = new Chat(id, name, ownerId, createdAt, chatMembers, messages);

        return (chat, error);
    }

    private Chat(Guid id, string name, Guid ownerId, DateTimeOffset createdAt, ICollection<ChatMember>? chatMembers = null, ICollection<Message>? messages = null)
    {
        Id = id;
        Name = name;
        OwnerId = ownerId;
        CreatedAt = createdAt;
        ChatMembers = chatMembers;
        Messages = messages;
    }

    public Guid Id { get; set; }

    public string Name { get; set; }

    public Guid OwnerId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<ChatMember>? ChatMembers { get; set; }

    public ICollection<Message>? Messages { get; set; }
}
