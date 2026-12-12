using ChatService.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatService.DataAccess.Configurations;

public class ChatUserConfiguration : IEntityTypeConfiguration<ChatUserEntity>
{
    public void Configure(EntityTypeBuilder<ChatUserEntity> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.UserName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.IsDeleted)
            .IsRequired();
    }
}
