using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Models;

namespace ChatService.Application.Services;

public class MessageService : IMessageService
{
    private readonly IMessageRepository _messagesRepository;
    public MessageService(IMessageRepository messageRepository)
    {
        _messagesRepository = messageRepository;
    }

    public async Task<Guid> Create(Message message)
    {
        return await _messagesRepository.Create(message);
    }

    public async Task<Guid> Delete(Guid id)
    {
        return await _messagesRepository.Delete(id);
    }

    public async Task<List<Message>> GetAll()
    {
        return await _messagesRepository.GetAll();
    }

    public async Task<Guid> Update(Message message)
    {
        return await _messagesRepository.Update(message);
    }
}
