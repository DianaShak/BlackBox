using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Models;

namespace ChatService.Application.Services;

public class ChatService : IChatService
{
    private readonly IChatRepository _chatsRepository;
    public ChatService(IChatRepository сhatRepository)
    {
        _chatsRepository = сhatRepository;
    }

    public async Task<Guid> CreateChat(Chat chat)
    {
        return await _chatsRepository.Create(chat);
    }

    public async Task<Guid> DeleteChat(Guid id)
    {
        return await _chatsRepository.Delete(id);
    }

    public async Task<List<Chat>> GetAllChats()
    {
        return await _chatsRepository.GetAll();
    }

    public async Task<Guid> UpdateChat(Chat chat)
    {
        return await _chatsRepository.Update(chat);
    }
}
