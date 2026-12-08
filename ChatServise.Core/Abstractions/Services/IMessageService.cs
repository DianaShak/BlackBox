using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions.Service;

public interface IMessageService
{
    /// <summary>
    /// Создать сообщение.
    /// </summary>
    /// <param name="message">Сообщение.</param>
    /// <returns>ИД сообщения.</returns>
    Task<Guid> Create(Message message);

    /// <summary>
    /// Удалить сообщение.
    /// </summary>
    /// <param name="messageId">ИД сообщения.</param>
    /// <param name="currentUserId">ИД пользователя.</param>
    /// <returns>ИД сообщения.</returns>
    Task<Guid> Delete(Guid messageId, Guid currentUserId);

    /// <summary>
    /// Получить все сообщения.
    /// </summary>
    /// <returns>Сообщения.</returns>
    Task<List<Message>> GetAll();

    /// <summary>
    /// Получить сообщения чата.
    /// </summary>
    /// <param name="chatId">ИД чата.</param>
    /// <param name="currentUserId">ИД участника чата.</param>
    /// <param name="skip">0 по умолчанию - пропустить сообщений.</param>
    /// <param name="take">50 по умолчанию - количество сообщений.</param>
    /// <returns>Сообщения чата.</returns>
    Task<List<Message>> GetByChatId(Guid chatId, Guid currentUserId, int skip = 0, int take = 50);

    /// <summary>
    /// Обновить сообщение.
    /// </summary>
    /// <param name="messageId">ИД сообщения.</param>
    /// <param name="newContent">Текст сообщения.</param>
    /// <param name="currentUserId">ИД пользователя.</param>
    /// <returns>ИД сообщения.</returns>
    Task<Guid> Update(Guid messageId, string newContent, Guid currentUserId);
}
