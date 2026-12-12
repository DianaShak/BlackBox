using BlackBox.Contracts.Events;
using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Models;
using MassTransit;

namespace ChatService.Application.Services;

public class MessageService : IMessageService
{
    private readonly IMessageRepository _messagesRepository;
    private readonly IChatMemberRepository _chatMembersRepository;
    private readonly IPublishEndpoint _publishEndpoint; // <-- Внедряем MassTransit

    public MessageService(
        IMessageRepository messageRepository,
        IChatMemberRepository chatMembersRepository,
        IPublishEndpoint publishEndpoint)
    {
        _messagesRepository = messageRepository;
        _chatMembersRepository = chatMembersRepository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Guid> Create(Message message)
    {
        // Проверяем, что отправитель состоит в этом чате
        var member = await _chatMembersRepository.GetByChatAndUserId(message.ChatId, message.AuthorId);
        if (member is null)
            throw new UnauthorizedAccessException("Вы не являетесь участником этого чата.");

        var messageId = await _messagesRepository.Create(message);

        // Логируем отправку сообщения (сам текст в лог не пишем ради приватности и экономии места)
        await _publishEndpoint.Publish(new AuditLogEvent(
            ServiceName: "ChatService",
            Action: "MessageSent",
            UserId: message.AuthorId,
            Description: $"Отправлено сообщение {messageId} в чат {message.ChatId}",
            CreatedAt: DateTimeOffset.UtcNow));

        return messageId;
    }

    public async Task<Guid> Delete(Guid messageId, Guid currentUserId)
    {
        var message = await _messagesRepository.GetById(messageId)
            ?? throw new KeyNotFoundException("Сообщение не найдено.");

        // Если удаляет не автор — проверяем, является ли он админом или владельцем чата
        if (message.AuthorId != currentUserId)
        {
            var member = await _chatMembersRepository.GetByChatAndUserId(message.ChatId, currentUserId);
            if (member is null || (member.Role != MemberRole.Owner && member.Role != MemberRole.Admin))
                throw new UnauthorizedAccessException("Недостаточно прав для удаления этого сообщения.");
        }

        var deletedId = await _messagesRepository.Delete(messageId);

        await _publishEndpoint.Publish(new AuditLogEvent(
            ServiceName: "ChatService",
            Action: "MessageDeleted",
            UserId: currentUserId,
            Description: $"Удалено сообщение {messageId} из чата {message.ChatId}",
            CreatedAt: DateTimeOffset.UtcNow));

        return deletedId;
    }

    public async Task<List<Message>> GetAll()
    {
        return await _messagesRepository.GetAll();
    }

    public async Task<List<Message>> GetByChatId(Guid chatId, Guid currentUserId, int skip = 0, int take = 50)
    {
        // Запрещаем читать историю чата тем, кто в нём не состоит
        var member = await _chatMembersRepository.GetByChatAndUserId(chatId, currentUserId);
        if (member is null)
            throw new UnauthorizedAccessException("Нет доступа к сообщениям этого чата.");

        return await _messagesRepository.GetByChatId(chatId, skip, take);
    }

    public async Task<Guid> Update(Guid messageId, string newContent, Guid currentUserId)
    {
        var existingMessage = await _messagesRepository.GetById(messageId)
            ?? throw new KeyNotFoundException("Сообщение не найдено.");

        // Редактировать может только автор
        if (existingMessage.AuthorId != currentUserId)
            throw new UnauthorizedAccessException("Вы можете редактировать только свои сообщения.");

        // Валидируем новый текст через доменную модель.
        var (updatedMessage, error) = Message.Create(
            existingMessage.Id,
            existingMessage.ChatId,
            existingMessage.AuthorId,
            newContent,
            existingMessage.SentAt);

        if (!string.IsNullOrWhiteSpace(error))
            throw new ArgumentException(error);

        var updatedId = await _messagesRepository.Update(updatedMessage);

        await _publishEndpoint.Publish(new AuditLogEvent(
            ServiceName: "ChatService",
            Action: "MessageUpdated",
            UserId: currentUserId,
            Description: $"Отредактировано сообщение {messageId} в чате {existingMessage.ChatId}",
            CreatedAt: DateTimeOffset.UtcNow));

        return updatedId;
    }
}
