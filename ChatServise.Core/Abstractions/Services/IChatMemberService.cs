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

    /// <summary>
    /// Добавить участника чата.
    /// </summary>
    /// <param name="chatId">ИД чата.</param>
    /// <param name="targetUserId">Кого добавляем в чат.</param>
    /// <param name="currentUserId">Пользователь добавляющий в чат.</param>
    /// <returns>ИД добавленного пользователя.</returns>
    Task<Guid> AddMember(Guid chatId, Guid targetUserId, Guid currentUserId);

    /// <summary>
    /// Получить участников чата. Список участников видят только те, кто сам состоит в этом чате.
    /// </summary>
    /// <param name="chatId">ИД чата.</param>
    /// <param name="currentUserId">ИД пользователя.</param>
    /// <returns>Участники чата.</returns>
    Task<List<ChatMember>> GetChatMembers(Guid chatId, Guid currentUserId);

    /// <summary>
    /// Изменить роль участника чата.
    /// </summary>
    /// <param name="chatId">ИД чата.</param>
    /// <param name="targetUserId">ИД участника чата (кому меняем роль).</param>
    /// <param name="newRole">Роль.</param>
    /// <param name="currentUserId">ИД пользователя (редактор роли).</param>
    /// <returns>ИД участника чата (кому изменили роль).</returns>
    Task<Guid> ChangeRole(Guid chatId, Guid targetUserId, MemberRole newRole, Guid currentUserId);

    /// <summary>
    /// Удалить участника чата из чата.
    /// </summary>
    /// <param name="chatId">ИД чата.</param>
    /// <param name="targetUserId">ИД участника (удаляем его).</param>
    /// <param name="currentUserId">ИД участника (удаляющего).</param>
    /// <returns></returns>
    Task RemoveMember(Guid chatId, Guid targetUserId, Guid currentUserId);
}
