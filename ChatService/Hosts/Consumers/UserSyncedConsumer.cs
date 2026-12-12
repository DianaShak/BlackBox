using BlackBox.Contracts.Events;
using ChatService.DataAccess;
using ChatService.DataAccess.Entities;
using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Models;
using MassTransit;

namespace ChatService.API.Consumers;

public class UserSyncedConsumer : IConsumer<UserSyncedEvent>
{
    private readonly IChatUserRepository _userRepository;

    public UserSyncedConsumer(IChatUserRepository chatUserRepository)
    {
        _userRepository = chatUserRepository;
    }

    public async Task Consume(ConsumeContext<UserSyncedEvent> context)
    {
        var msg = context.Message;
        var user = new ChatUser(msg.UserId, msg.UserName, msg.IsDeleted);
        await _userRepository.Upsert(user);
    }
}
