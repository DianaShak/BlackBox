using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions.Repositories;

public interface IChatRepository
{
    public Task<List<Chat>> GetAll();
    public Task<Chat?> GetById(Guid id);
    public Task<Guid> Create(Chat chat);
    public Task<Guid> Update(Chat chat);
    public Task<Guid> Delete(Guid id);
}
