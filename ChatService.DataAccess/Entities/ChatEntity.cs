namespace ChatService.DataAccess.Entities;

public class ChatEntity
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Guid OwnerId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Св-во навигации для связанных св-в.
    /// </summary>
    public virtual ICollection<ChatMemberEntity> ChatMembers { get; set; } = new List<ChatMemberEntity>();

    /// <summary>
    /// Св-во навигации для связанных св-в.
    /// </summary>
    public virtual ICollection<MessageEntity> Messages { get; set; } = new List<MessageEntity>();
}
