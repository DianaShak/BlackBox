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
    /// <param name="id">ИД сообщения.</param>
    /// <returns>ИД сообщения.</returns>
    Task<Guid> Delete(Guid id);

    /// <summary>
    /// Получить все сообщения.
    /// </summary>
    /// <returns>Сообщения.</returns>
    Task<List<Message>> GetAll();

    /// <summary>
    /// Обновить сообщение.
    /// </summary>
    /// <param name="id">Сообщение.</param>
    /// <returns>ИД сообщения.</returns>
    Task<Guid> Update(Message message);
}
