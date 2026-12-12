namespace ChatService.API.Contracts;

public class MessageContracts
{
    public record SendMessageRequest(string Content);

    public record UpdateMessageRequest(string Content);

    public record MessageResponse(
        Guid Id,
        Guid ChatId,
        Guid AuthorId,
        string? Content,
        DateTimeOffset SentAt);
}
