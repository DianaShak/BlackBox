using ChatService.DataAccess.Entities;
using ChatServise.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatService.DataAccess.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<MessageEntity>
{
    public void Configure(EntityTypeBuilder<MessageEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Content).HasMaxLength(Message.MAX_CONTENT_LENGTH);
        builder.HasIndex(x => new { x.ChatId, x.SentAt });              // выборка сообщений чата
    }
}
