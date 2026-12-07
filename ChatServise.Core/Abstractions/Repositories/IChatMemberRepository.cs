using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions.Repositories;

public interface IChatMemberRepository
{
    public Task<List<ChatMember>> GetAll();

    /// <summary>
    /// Получить участников конкретного чата.
    /// </summary>
    /// <param name="chatId">ИД чата.</param>
    /// <returns>Участники конкретного чата.</returns>
    public Task<List<ChatMember>> GetByChatId(Guid chatId);

    /// <summary>
    /// Найти конкретного участника чата.
    /// </summary>
    /// <param name="chatId">ИД чата.</param>
    /// <param name="userId">ИД пользователя.</param>
    /// <returns></returns>
    public Task<ChatMember?> GetByChatAndUserId(Guid chatId, Guid userId);
    public Task<Guid> Create(ChatMember chatMember);
    public Task<Guid> Update(ChatMember chatMember);
    public Task<Guid> Delete(Guid id);

    /// <summary>
    /// Удалить конкретного участника чата.
    /// </summary>
    /// <param name="chatId">ИД чата.</param>
    /// <param name="userId">ИД участника чата.</param>
    /// <returns></returns>
    public Task DeleteByChatAndUserId(Guid chatId, Guid userId);
}
