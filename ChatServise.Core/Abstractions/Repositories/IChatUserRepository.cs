using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions.Repositories;

public interface IChatUserRepository
{
    Task<ChatUser?> GetById(Guid id);
    Task<bool> ExistsAndActive(Guid id);
    Task Upsert(ChatUser user); // Создаст или обновит запись при получении события из RabbitMQ
}
