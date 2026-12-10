namespace BlackBox.Contracts.Events;

/// <summary>
/// Событие, которое публикует UserService, а слушает ваш ChatService.
/// </summary>
public record UserSyncedEvent(Guid UserId, string UserName, bool IsDeleted);
