using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Models;

namespace ChatService.Application.Services;

public class ChatMemberService : IChatMemberService
{
    private readonly IChatMemberRepository _chatMembersRepository;
    public ChatMemberService(IChatMemberRepository сhatMemberRepository)
    {
        _chatMembersRepository = сhatMemberRepository;
    }

    public async Task<Guid> CreateChatMember(ChatMember chatMember)
    {
        return await _chatMembersRepository.Create(chatMember);
    }

    public async Task<Guid> DeleteChatMember(Guid id)
    {
        return await _chatMembersRepository.Delete(id);
    }

    public async Task<List<ChatMember>> GetAllChatMembers()
    {
        return await _chatMembersRepository.GetAll();
    }

    public async Task<Guid> UpdateChatMember(ChatMember chatMember)
    {
        return await _chatMembersRepository.Update(chatMember);
    }
}
