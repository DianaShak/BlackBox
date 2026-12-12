using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions.Service;

public interface IChatService
{
    /// <summary>
    /// Создать чат.
    /// </summary>
    /// <param name="chat">Чат.</param>
    /// <returns>ИД чата.</returns>
    Task<Guid> CreateChat(Chat chat);

    /// <summary>
    /// Удалить чат.
    /// </summary>
    /// <param name="chatId">ИД чата.</param>
    /// <param name="currentUserId">ИД создателя чата.</param>
    /// <returns>ИД чата.</returns>
    Task<Guid> DeleteChat(Guid chatId, Guid currentUserId);

    /// <summary>
    /// Получить все чаты.
    /// </summary>
    /// <returns>Чаты.</returns>
    Task<List<Chat>> GetAllChats();

    /// <summary>
    /// Обновить чат.
    /// </summary>
    /// <param name="chat">Чат.</param>
    /// <param name="currentUserId">ИД пользователя чата.</param>
    /// <returns>ИД чата.</returns>
    Task<Guid> UpdateChat(Chat chat, Guid currentUserId);
}
