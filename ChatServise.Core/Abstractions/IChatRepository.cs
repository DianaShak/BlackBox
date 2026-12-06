using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions;

public interface IChatRepository
{
    public Task<List<Chat>> Get();
    public Task<Guid> Create(Chat chat);
    public Task<Guid> Update(Chat chat);
    public Task<Guid> Delete(Guid id);
}
