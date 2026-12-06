using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions;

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
    /// <param name="id">Идентификатор.</param>
    /// <returns>ИД чата.</returns>
    Task<Guid> DeleteChat(Guid id);

    /// <summary>
    /// Получить все чаты.
    /// </summary>
    /// <returns>Чаты.</returns>
    Task<List<Chat>> GetAllChats();

    /// <summary>
    /// Обновить чат.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <returns>ИД чата.</returns>
    Task<Guid> UpdateChat(Chat chat);

    /*/// <summary>
    /// Получить чат.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <returns>Чат.</returns>
    Task<Chat> GetById(Guid id);

    /// <summary>
    /// Обновить чат и состав учасников.
    /// Для показа unit of work.
    /// </summary>
    /// <param name="id">id</param>
    /// <param name="updatingChatWithMembersDto"></param>
    Task UpdatingWithMembersAsync(Guid id, UpdatingChatWithMembersDto updatingChatWithMembersDto);

    /// <summary>
    /// Изменить чат.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    /// <param name="updatingChatDto">ДТО редактируемого чата.</param>
    Task UpdateAsync(Guid id, UpdatingChatDto updatingChatDto);

    /// <summary>
    /// Удалить курс.
    /// </summary>
    /// <param name="id">Идентификатор.</param>
    Task DeleteAsync(Guid id);

    /// <summary>
    /// Получить постраничный список.
    /// </summary>
    /// <param name="filterDto">ДТО фильтра.</param>
    /// <returns>Список чатов.</returns>
    //Task<ICollection<ChatDto>> GetPagedAsync(ChatFilterDto filterDto);

    //Task<IEnumerable<ChatInfoDto>> GetChatInfosAsync(string fieldsToSelect);*/
}
