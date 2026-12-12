namespace Domain.Entities.Entities;

public class Message
{
    public Guid Id { get; set; }

    public Guid ChatId { get; set; }

    public Guid AuthorId { get; set; }

    public string? Content { get; set; }

    public DateTime SentAt { get; set; }
}
