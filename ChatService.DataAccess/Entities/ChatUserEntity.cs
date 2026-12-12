namespace ChatService.DataAccess.Entities;

/// <summary>
/// Упрощённая сущность пользователя, чтобы ChatService знал, какие пользователи зарегистрированы в системе.
/// </summary>
public class ChatUserEntity
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}
