using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Models;

namespace ChatService.Application.Services;

public class ChatService : IChatService
{
    private readonly IChatRepository _chatsRepository;
    private readonly IChatMemberRepository _chatMembersRepository;

    public ChatService(IChatRepository chatRepository, IChatMemberRepository chatMembersRepository)
    {
        _chatsRepository = chatRepository;
        _chatMembersRepository = chatMembersRepository;
    }

    public async Task<Guid> CreateChat(Chat chat)
    {
        // 1. Создаём сам чат
        var chatId = await _chatsRepository.Create(chat);

        // 2. Автоматически добавляем создателя чата как участника с ролью Owner
        var (ownerMember, error) = ChatMember.Create(
            Guid.NewGuid(),
            chatId,
            chat.OwnerId,
            MemberRole.Owner,
            DateTimeOffset.UtcNow);

        if (!string.IsNullOrWhiteSpace(error))
            throw new InvalidOperationException(error);

        await _chatMembersRepository.Create(ownerMember);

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
