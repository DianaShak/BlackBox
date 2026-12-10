using BlackBox.Contracts.Events;
using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Models;
using MassTransit;

namespace ChatService.Application.Services;

public class ChatService : IChatService
{
    private readonly IChatRepository _chatsRepository;
    private readonly IChatMemberRepository _chatMembersRepository;
    private readonly IChatUserRepository _userRepository;
    private readonly IPublishEndpoint _publishEndpoint; // <-- Внедряем MassTransit

    public ChatService(
        IChatRepository chatRepository,
        IChatMemberRepository chatMembersRepository,
        IChatUserRepository userRepository,
        IPublishEndpoint publishEndpoint)
    {
        _chatsRepository = chatRepository;
        _chatMembersRepository = chatMembersRepository;
        _userRepository = userRepository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Guid> CreateChat(Chat chat)
    {
        // 1. Проверяем, что создатель чата существует и активен в локальной проекции
        var ownerExists = await _userRepository.ExistsAndActive(chat.OwnerId);
        if (!ownerExists)
            throw new KeyNotFoundException("Пользователь-создатель не найден или удалён.");

        // 2. Создаём сам чат
        var chatId = await _chatsRepository.Create(chat);

        // 3. Автоматически добавляем создателя чата как участника с ролью Owner
        var (ownerMember, error) = ChatMember.Create(
            Guid.NewGuid(),
            chatId,
            chat.OwnerId,
            MemberRole.Owner,
            DateTimeOffset.UtcNow);

        if (!string.IsNullOrWhiteSpace(error))
            throw new InvalidOperationException(error);

        await _chatMembersRepository.Create(ownerMember);

        // Отправляем событие в RabbitMQ для LogService
        await _publishEndpoint.Publish(new AuditLogEvent(
            ServiceName: "ChatService",
            Action: "ChatCreated",
            UserId: chat.OwnerId,
            Description: $"Создан чат '{chat.Name}' (ID: {chatId})",
            CreatedAt: DateTimeOffset.UtcNow));

        return chatId;
    }

    public async Task<Guid> DeleteChat(Guid chatId, Guid currentUserId)
    {
        var chat = await _chatsRepository.GetById(chatId)
            ?? throw new KeyNotFoundException("Чат не найден.");

        if (chat.OwnerId != currentUserId)
            throw new UnauthorizedAccessException("Удалить чат может только его владелец.");

        return await _chatsRepository.Delete(chatId);
    }

    public async Task<List<Chat>> GetAllChats()
    {
        return await _chatsRepository.GetAll();
    }

    public async Task<Guid> UpdateChat(Chat chat, Guid currentUserId)
    {
        var member = await _chatMembersRepository.GetByChatAndUserId(chat.Id, currentUserId);

        if (member is null || (member.Role != MemberRole.Owner && member.Role != MemberRole.Admin))
            throw new UnauthorizedAccessException("Недостаточно прав для изменения чата.");

        return await _chatsRepository.Update(chat);
    }
}
