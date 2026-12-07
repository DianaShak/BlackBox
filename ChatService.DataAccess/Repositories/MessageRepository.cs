using ChatService.DataAccess.Mappers;
using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatService.DataAccess.Repositories;

public class MessageRepository : IMessageRepository
{
    ChatServiceContext _context;

    public MessageRepository(ChatServiceContext context)
    {
        _context = context;
    }

    public async Task<Guid> Create(Message message)
    {
        var messageEntity = MessageMapper.MapToModel(message);

        await _context.Messages.AddAsync(messageEntity);
        await _context.SaveChangesAsync();

        return messageEntity.Id;
    }

    public async Task<Guid> Delete(Guid id)
    {
        await _context.Messages
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

        return id;
    }

    public async Task<List<Message>> GetAll()
    {
        var chatEntities = await _context.Messages
            .AsNoTracking()
            .ToListAsync();

        var messages = chatEntities
            .Select(MessageMapper.MapFromModel)
            .ToList();

        return messages;
    }

    public async Task<Guid> Update(Message message)
    {
        // ExecuteUpdateAsync обновляет ТОЛЬКО скалярные колонки самой таблицы Messages.
        // Чаты и участники добавляются/удаляются через свои репозитории или отдельные методы.
        await _context.Messages
            .Where(x => x.Id == message.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.ChatId, message.ChatId)
                .SetProperty(x => x.AuthorId, message.AuthorId)
                .SetProperty(x => x.Content, message.Content));

        return message.Id;
    }
}
