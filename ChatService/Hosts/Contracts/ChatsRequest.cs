using ChatServise.Core.Models;

namespace ChatService.API.Contracts;

public record ChatsRequest(string Name, Guid OwnerId, DateTimeOffset CreatedAt, ICollection<ChatMember>? ChatMembers = null, ICollection<Message>? Messages = null);