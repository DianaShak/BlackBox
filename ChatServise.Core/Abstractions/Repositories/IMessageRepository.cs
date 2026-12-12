using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions.Repositories;

public interface IMessageRepository
{
    public Task<List<Message>> GetAll();
    public Task<List<Message>> GetByChatId(Guid chatId, int skip = 0, int take = 50);
    public Task<Message?> GetById(Guid id);
    public Task<Guid> Create(Message message);
    public Task<Guid> Update(Message message);
    public Task<Guid> Delete(Guid id);
}
