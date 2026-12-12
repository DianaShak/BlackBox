namespace ChatService.DataAccess.Entities;

public class MessageEntity
{
    public Guid Id { get; set; }

    public Guid ChatId { get; set; }
    public virtual ChatEntity? Chat { get; set; } // Навигационное св-во.

    public Guid AuthorId { get; set; }

    public string Content { get; set; }

    public DateTimeOffset SentAt { get; set; }
}
