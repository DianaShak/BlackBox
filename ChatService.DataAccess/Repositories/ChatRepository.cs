using ChatService.DataAccess.Entities;
using ChatService.DataAccess.Mappers;
using ChatServise.Core.Abstractions;
using ChatServise.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatService.DataAccess.Repositories;

public class ChatRepository : IChatRepository
{
    ChatServiceContext _context;

    public ChatRepository(ChatServiceContext context)
    {
        _context = context;
    }

    public async Task<List<Chat>> Get()
    {
        var chatEntities = await _context.Chats
            .AsNoTracking()
            .ToListAsync();

        var chats = chatEntities
            .Select(ChatMapper.MapFromModel)
            .ToList();

        return chats;
    }

    // Рекомендуемый метод для загрузки конкретного чата вместе с участниками и сообщениями.
    public async Task<Chat?> GetById(Guid id)
    {
        var chatEntity = await _context.Chats
            .AsNoTracking()
            .Include(x => x.ChatMembers)
            .Include(x => x.Messages)
            .FirstOrDefaultAsync(x => x.Id == id);

        return chatEntity is null ? null : ChatMapper.MapFromModel(chatEntity);
    }

    public async Task<Guid> Create(Chat chat)
    {
        var chatEntity = ChatMapper.MapToModel(chat);

        await _context.Chats.AddAsync(chatEntity);
        await _context.SaveChangesAsync();

        return chatEntity.Id;
    }

    public async Task<Guid> Update(Chat chat)
    {
        // ExecuteUpdateAsync обновляет ТОЛЬКО скалярные колонки самой таблицы Chats.
        // Сообщения и участники добавляются/удаляются через свои репозитории или отдельные методы.
        await _context.Chats
            .Where(x => x.Id == chat.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Name, chat.Name)
                .SetProperty(x => x.OwnerId, chat.OwnerId));

        return chat.Id;
    }

    public async Task<Guid> Delete(Guid id)
    {
        await _context.Chats
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

        return id;
    }
}
