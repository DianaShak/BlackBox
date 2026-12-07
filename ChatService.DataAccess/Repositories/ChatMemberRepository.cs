using ChatService.DataAccess.Mappers;
using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatService.DataAccess.Repositories;

public class ChatMemberRepository : IChatMemberRepository
{
    ChatServiceContext _context;

    public ChatMemberRepository(ChatServiceContext context)
    {
        _context = context;
    }

    public async Task<Guid> Create(ChatMember chatMember)
    {
        var chatMemberEntity = ChatMemberMapper.MapToModel(chatMember);

        await _context.ChatMembers.AddAsync(chatMemberEntity);
        await _context.SaveChangesAsync();

        return chatMemberEntity.Id;
    }

    public async Task<Guid> Delete(Guid id)
    {
        await _context.ChatMembers
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

        return id;
    }

    public async Task<List<ChatMember>> GetAll()
    {
        var chatEntities = await _context.ChatMembers
            .AsNoTracking()
            .ToListAsync();

        var chatMembers = chatEntities
            .Select(ChatMemberMapper.MapFromModel)
            .ToList();

        return chatMembers;
    }

    public async Task<Guid> Update(ChatMember chatMember)
    {
        // ExecuteUpdateAsync обновляет ТОЛЬКО скалярные колонки самой таблицы ChatMembers.
        // Сообщения и чаты добавляются/удаляются через свои репозитории или отдельные методы.
        await _context.ChatMembers
            .Where(x => x.Id == chatMember.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.ChatId, chatMember.ChatId)
                .SetProperty(x => x.UserId, chatMember.UserId)
                .SetProperty(x => x.Role, chatMember.Role));

        return chatMember.Id;
    }
}
