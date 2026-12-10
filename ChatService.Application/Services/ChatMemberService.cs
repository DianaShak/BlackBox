using BlackBox.Contracts.Events;
using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Models;
using MassTransit;

namespace ChatService.Application.Services;

public class ChatMemberService : IChatMemberService
{
    private readonly IChatMemberRepository _chatMembersRepository;
    private readonly IChatUserRepository _userRepository;
    private readonly IPublishEndpoint _publishEndpoint;

    public ChatMemberService(
        IChatMemberRepository chatMemberRepository,
        IChatUserRepository userRepository,
        IPublishEndpoint publishEndpoint)
    {
        _chatMembersRepository = chatMemberRepository;
        _userRepository = userRepository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Guid> CreateChatMember(ChatMember chatMember)
    {
        return await _chatMembersRepository.Create(chatMember);
    }

    public async Task<Guid> DeleteChatMember(Guid id)
    {
        return await _chatMembersRepository.Delete(id);
    }

    public async Task<List<ChatMember>> GetAllChatMembers()
    {
        return await _chatMembersRepository.GetAll();
    }

    public async Task<Guid> UpdateChatMember(ChatMember chatMember)
    {
        return await _chatMembersRepository.Update(chatMember);
    }

    public async Task<Guid> AddMember(Guid chatId, Guid targetUserId, Guid currentUserId)
    {
        // 1. Проверяем права того, кто добавляет
        var actor = await _chatMembersRepository.GetByChatAndUserId(chatId, currentUserId);
        if (actor is null || (actor.Role != MemberRole.Owner && actor.Role != MemberRole.Admin))
            throw new UnauthorizedAccessException("Только владелец или администратор может добавлять участников.");

        // 2. Проверяем, не состоит ли пользователь уже в чате (защита от нарушения уникального индекса)
        var existingMember = await _chatMembersRepository.GetByChatAndUserId(chatId, targetUserId);
        if (existingMember is not null)
            throw new InvalidOperationException("Пользователь уже состоит в этом чате.");

        // 3. Создаём нового участника с базовой ролью Member
        var (newMember, error) = ChatMember.Create(
            Guid.NewGuid(),
            chatId,
            targetUserId,
            MemberRole.Member,
            DateTimeOffset.UtcNow);

        if (!string.IsNullOrWhiteSpace(error))
            throw new ArgumentException(error);

        var memberId = await _chatMembersRepository.Create(newMember);

        // 5. Отправляем событие в RabbitMQ для LogService
        await _publishEndpoint.Publish(new AuditLogEvent(
            ServiceName: "ChatService",
            Action: "MemberAdded",
            UserId: currentUserId,
            Description: $"Пользователь {targetUserId} добавлен в чат {chatId}",
            CreatedAt: DateTimeOffset.UtcNow));

        return memberId;
    }

    public async Task<List<ChatMember>> GetChatMembers(Guid chatId, Guid currentUserId)
    {
        // Список участников видят только те, кто сам состоит в этом чате.
        var actor = await _chatMembersRepository.GetByChatAndUserId(chatId, currentUserId);
        if (actor is null)
            throw new UnauthorizedAccessException("Вы не являетесь участником этого чата.");

        return await _chatMembersRepository.GetByChatId(chatId);
    }

    public async Task<Guid> ChangeRole(Guid chatId, Guid targetUserId, MemberRole newRole, Guid currentUserId)
    {
        if (newRole == MemberRole.Owner)
            throw new ArgumentException("Нельзя назначить роль владельца через изменение роли.");

        var actor = await _chatMembersRepository.GetByChatAndUserId(chatId, currentUserId);
        if (actor is null || actor.Role != MemberRole.Owner)
            throw new UnauthorizedAccessException("Менять роли участников может только владелец чата.");

        var target = await _chatMembersRepository.GetByChatAndUserId(chatId, targetUserId)
            ?? throw new KeyNotFoundException("Участник не найден в этом чате.");

        target.Role = newRole;
        return await _chatMembersRepository.Update(target);
    }

    public async Task RemoveMember(Guid chatId, Guid targetUserId, Guid currentUserId)
    {
        var target = await _chatMembersRepository.GetByChatAndUserId(chatId, targetUserId)
            ?? throw new KeyNotFoundException("Участник не найден в этом чате.");

        if (target.Role == MemberRole.Owner)
            throw new InvalidOperationException("Владелец не может покинуть чат или быть исключённым.");

        // Сценарий 1: Пользователь сам выходит из чата
        if (targetUserId == currentUserId)
        {
            await _chatMembersRepository.Delete(target.Id);
            return;
        }

        // Сценарий 2: Одного участника исключает другой
        var actor = await _chatMembersRepository.GetByChatAndUserId(chatId, currentUserId);
        if (actor is null)
            throw new UnauthorizedAccessException("Вы не являетесь участником этого чата.");

        bool canKick = actor.Role == MemberRole.Owner ||
                       (actor.Role == MemberRole.Admin && target.Role == MemberRole.Member);

        if (!canKick)
            throw new UnauthorizedAccessException("Недостаточно прав для исключения этого участника.");

        await _chatMembersRepository.Delete(target.Id);
    }
}
