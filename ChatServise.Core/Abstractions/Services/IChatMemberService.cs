using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions.Service;

public interface IChatMemberService
{
    /// <summary>
    /// Создать участника чата.
    /// </summary>
    /// <param name="chat">Участник чата.</param>
    /// <returns>ИД участника чата.</returns>
    Task<Guid> CreateChatMember(ChatMember chatMember);

    /// <summary>
    /// Удалить участника чата.
    /// </summary>
    /// <param name="id">ИД участника чата.</param>
    /// <returns>ИД участника чата.</returns>
    Task<Guid> DeleteChatMember(Guid id);

    /// <summary>
    /// Получить всех участников чата.
    /// </summary>
    /// <returns>Участники чата.</returns>
    Task<List<ChatMember>> GetAllChatMembers();

    /// <summary>
    /// Обновить участника чата.
    /// </summary>
    /// <param name="chatMember">Участник чата.</param>
    /// <returns>ИД участника чата.</returns>
    Task<Guid> UpdateChatMember(ChatMember chatMember);
}
