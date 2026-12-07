using ChatServise.Core.Models;

namespace ChatServise.Core.Abstractions.Repositories;

public interface IChatMemberRepository
{
    public Task<List<ChatMember>> GetAll();
    public Task<Guid> Create(ChatMember chatMember);
    public Task<Guid> Update(ChatMember chatMember);
    public Task<Guid> Delete(Guid id);
}
