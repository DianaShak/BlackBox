using ChatService.DataAccess.Entities;
using ChatServise.Core.Models;

namespace ChatService.DataAccess.Mappers;

public static class MessageMapper
{
    public static Message MapFromModel(MessageEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var (message, error) = Message.Create(
            entity.Id,
            entity.ChatId,
            entity.AuthorId,
            entity.Content ?? string.Empty,
            entity.SentAt);

        if (!string.IsNullOrWhiteSpace(error))
            throw new InvalidOperationException(error);

        return message;
    }

    public static MessageEntity MapToModel(Message message)
    {
        ArgumentNullException.ThrowIfNull(message);

        return new MessageEntity
        {
            Id = message.Id,
            ChatId = message.ChatId,
            AuthorId = message.AuthorId,
            Content = message.Content,
            SentAt = message.SentAt
            // Свойство Chat оставляем null — достаточно ChatId
        };
    }
}
