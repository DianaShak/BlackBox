using ChatService.DataAccess.Entities;
using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatService.DataAccess.Repositories;

public class ChatUserRepository : IChatUserRepository
{
    private readonly ChatServiceContext _context;

    public ChatUserRepository(ChatServiceContext context)
    {
        _context = context;
    }

    public async Task<ChatUser?> GetById(Guid id)
    {
        var entity = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);

        return entity is null ? null : new ChatUser(entity.Id, entity.UserName, entity.IsDeleted);
    }

    public async Task<bool> ExistsAndActive(Guid id)
    {
        return await _context.Users
            .AsNoTracking()
            .AnyAsync(u => u.Id == id && !u.IsDeleted);
    }

    public async Task Upsert(ChatUser user)
    {
        var existing = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);

        if (existing is null)
        {
            await _context.Users.AddAsync(new ChatUserEntity
            {
                Id = user.Id,
                UserName = user.UserName,
                IsDeleted = user.IsDeleted
            });
        }
        else
        {
            existing.UserName = user.UserName;
            existing.IsDeleted = user.IsDeleted;
        }

        await _context.SaveChangesAsync();
    }
}
