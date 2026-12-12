using ChatService.DataAccess.Mappers;
using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatService.DataAccess.Repositories;

public class ChatMemberRepository : IChatMemberRepository
{
    private readonly ChatServiceContext _context;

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

    public async Task DeleteByChatAndUserId(Guid chatId, Guid userId)
    {
        await _context.ChatMembers
            .Where(x => x.ChatId == chatId && x.UserId == userId)
            .ExecuteDeleteAsync();
    }

    public async Task<List<ChatMember>> GetAll()
    {
        var memberEntities = await _context.ChatMembers
            .AsNoTracking()
            .ToListAsync();

        var chatMembers = memberEntities
            .Select(ChatMemberMapper.MapFromModel)
            .ToList();

        return chatMembers;
    }

    public async Task<List<ChatMember>> GetByChatId(Guid chatId)
    {
        var memberEntities = await _context.ChatMembers
            .AsNoTracking()
            .Where(x => x.ChatId == chatId)
            .ToListAsync();

        return memberEntities
            .Select(ChatMemberMapper.MapFromModel)
            .ToList();
    }

    public async Task<ChatMember?> GetByChatAndUserId(Guid chatId, Guid userId)
    {
        var memberEntity = await _context.ChatMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ChatId == chatId && x.UserId == userId);

        return memberEntity is null ? null : ChatMemberMapper.MapFromModel(memberEntity);
    }

    public async Task<Guid> Update(ChatMember chatMember)
    {
        // ExecuteUpdateAsync обновляет ТОЛЬКО скалярные колонки самой таблицы ChatMembers.
        // Сообщения и чаты добавляются/удаляются через свои репозитории или отдельные методы.
        await _context.ChatMembers
            .Where(x => x.Id == chatMember.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Role, chatMember.Role));

        return chatMember.Id;
    }
}
