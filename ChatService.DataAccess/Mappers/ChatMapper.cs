using ChatService.DataAccess.Entities;
using ChatServise.Core.Models;

namespace ChatService.DataAccess.Mappers;

public static class ChatMapper
{
    /// <summary>
    /// Преобразовать из ChatEntity в доменную модель Chat.
    /// </summary>
    /// <param name="chatEntity">ChatEntity.</param>
    /// <returns>Доменная модель Chat.</returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static Chat MapFromModel(ChatEntity chatEntity)
    {
        ArgumentNullException.ThrowIfNull(chatEntity);

        // Маппим вложенные коллекции, если они были загружены (через Include)
        var members = chatEntity.ChatMembers?
            .Select(ChatMemberMapper.MapFromModel)
            .ToList();

        var messages = chatEntity.Messages?
            .Select(MessageMapper.MapFromModel)
            .ToList();

        var (chat, error) = Chat.Create(chatEntity.Id, chatEntity.Name, chatEntity.OwnerId, chatEntity.CreatedAt, members, messages);

        if (!string.IsNullOrWhiteSpace(error))
            throw new InvalidOperationException(error);

        return chat;
    }

    /// <summary>
    /// Преобразовать из доменной модели Chat в ChatEntity.
    /// </summary>
    /// <param name="chat">Доменная модель Chat.</param>
    /// <returns>ChatEntity.</returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static ChatEntity MapToModel(Chat chat)
    {
        ArgumentNullException.ThrowIfNull(chat);

        return new ChatEntity
        {
            Id = chat.Id,
            Name = chat.Name,
            OwnerId = chat.OwnerId,
            CreatedAt = chat.CreatedAt,
            // Если коллекция в домене null, возвращаем пустой список, чтобы не нарушить инициализацию в ChatEntity
            ChatMembers = chat.ChatMembers?
                .Select(ChatMemberMapper.MapToModel)
                .ToList() ?? new List<ChatMemberEntity>(),
            Messages = chat.Messages?
                .Select(MessageMapper.MapToModel)
                .ToList() ?? new List<MessageEntity>(),
        };
    }
}
