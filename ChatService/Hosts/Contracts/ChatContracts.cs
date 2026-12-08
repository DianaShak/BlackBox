namespace ChatService.API.Contracts;

public class ChatContracts
{
    public record CreateChatRequest(string Name);

    public record UpdateChatRequest(string Name);

    public record ChatResponse(
        Guid Id,
        string Name,
        Guid OwnerId,
        DateTimeOffset CreatedAt);
}
