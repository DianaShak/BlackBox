using ChatService.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatService.DataAccess;

public class ChatServiceContext : DbContext
{
    public ChatServiceContext(DbContextOptions<ChatServiceContext> options) : base(options)
    {
    }

    /// <summary>
    /// Чаты.
    /// </summary>
    public DbSet<ChatEntity> Chats { get; set; } = null!;

    /// <summary>
    /// Участник чата.
    /// </summary>
    public DbSet<ChatMemberEntity> ChatMembers { get; set; }

    /// <summary>
    /// Сообщения.
    /// </summary>
    public DbSet<MessageEntity> Messages { get; set; }

    /// <summary>
    /// Упрощённая сущность пользователя, чтобы ChatService знал, какие пользователи зарегистрированы в системе.
    /// </summary>
    public DbSet<ChatUserEntity> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ChatServiceContext).Assembly);
    }
}
