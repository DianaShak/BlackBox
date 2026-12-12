using ChatService.DataAccess.Mappers;
using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatService.DataAccess.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly ChatServiceContext _context;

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
        var messageEntities = await _context.Messages
            .AsNoTracking()
            .ToListAsync();

        var messages = messageEntities
            .Select(MessageMapper.MapFromModel)
            .ToList();

        return messages;
    }

    public async Task<List<Message>> GetByChatId(Guid chatId, int skip = 0, int take = 50)
    {
        var messageEntities = await _context.Messages
            .AsNoTracking()
            .Where(x => x.ChatId == chatId)
            .OrderByDescending(x => x.SentAt) // Сначала новые, чтобы пагинация работала с конца истории
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        // Возвращаем в хронологическом порядке для отображения в UI
        return messageEntities
            .OrderBy(x => x.SentAt)
            .Select(MessageMapper.MapFromModel)
            .ToList();
    }

    // Рекомендуемый метод для загрузки конкретного сообщения.
    public async Task<Message?> GetById(Guid id)
    {
        var messageEntity = await _context.Messages
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return messageEntity is null ? null : MessageMapper.MapFromModel(messageEntity);
    }

    public async Task<Guid> Update(Message message)
    {
        // ExecuteUpdateAsync обновляет ТОЛЬКО скалярные колонки самой таблицы Messages.
        // Чаты и участники добавляются/удаляются через свои репозитории или отдельные методы.
        await _context.Messages
            .Where(x => x.Id == message.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Content, message.Content));

        return message.Id;
    }
}
