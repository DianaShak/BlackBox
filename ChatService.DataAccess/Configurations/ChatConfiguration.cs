using ChatService.DataAccess.Entities;
using ChatServise.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatService.DataAccess.Configurations;

public class ChatConfiguration : IEntityTypeConfiguration<ChatEntity>
{
    public void Configure(EntityTypeBuilder<ChatEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name)
            .HasMaxLength(Chat.MAX_NAME_LENGTH)
            .IsRequired();

        builder.HasMany(x => x.Messages)
         .WithOne(x => x.Chat)
         .HasForeignKey(x => x.ChatId)
         .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.ChatMembers)
         .WithOne(x => x.Chat)
         .HasForeignKey(x => x.ChatId)
         .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.OwnerId);
    }
}
