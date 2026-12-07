using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions.Repositories;

public interface IMessageRepository
{
    public Task<List<Message>> GetAll();
    public Task<Guid> Create(Message message);
    public Task<Guid> Update(Message message);
    public Task<Guid> Delete(Guid id);
}
