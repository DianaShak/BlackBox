namespace ChatServise.Core.Models;

public class Message
{
    public const int MAX_CONTENT_LENGTH = 2000;

    public static (Message, string error) Create(Guid id, Guid chatId, Guid authorId, string content, DateTimeOffset sentAt)
    {
        var error = string.Empty;

        // TODO VS валидация.
        if (string.IsNullOrWhiteSpace(content) || content.Length > MAX_CONTENT_LENGTH)
        {
            error = $"Message content can't be empty.";
        }

        var message = new Message(id, chatId, authorId, content, sentAt);

        return (message, error);
    }

    private Message(Guid id, Guid chatId, Guid authorId, string content, DateTimeOffset sentAt)
    {
        Id = id;
        ChatId = chatId;
        AuthorId = authorId;
        Content = content;
        SentAt = sentAt;
    }

    public Guid Id { get; set; }

    public Guid ChatId { get; set; }

    public Guid AuthorId { get; set; }

    public string? Content { get; set; }

    public DateTimeOffset SentAt { get; set; }
}
