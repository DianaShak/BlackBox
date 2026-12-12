using ChatService.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatService.DataAccess.Configurations;

public class ChatMemberConfiguration : IEntityTypeConfiguration<ChatMemberEntity>
{
    public void Configure(EntityTypeBuilder<ChatMemberEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.ChatId, x.UserId }).IsUnique();   // один участник на чат
    }
}
