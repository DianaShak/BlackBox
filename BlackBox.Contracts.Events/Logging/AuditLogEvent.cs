namespace BlackBox.Contracts.Events;

/// <summary>
/// Публикуют все сервисы, слушает LogService. Событие, которое публикует ваш ChatService, а слушает LogService
/// </summary>
public record AuditLogEvent(
    string ServiceName, // "ChatService".
    string Action,      // "ChatCreated", "MessageSent", "MemberAdded".
    Guid? UserId,
    string Description,
    DateTimeOffset CreatedAt);
