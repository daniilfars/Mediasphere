using Application.Interfaces;
using MassTransit;
using Shared.Contracts;

namespace Application.Consumers;

public class UserCreatedConsumer : IConsumer<UserCreated>
{
    private readonly IUserSearchIndexer userSearchIndexer;

    public UserCreatedConsumer(IUserSearchIndexer _userSearchIndexer)
    {
        userSearchIndexer = _userSearchIndexer;
    }

    public async Task Consume(ConsumeContext<UserCreated> context)
    {
        await userSearchIndexer.IndexAsync(context.Message.Id, context.Message.UserName, context.CancellationToken);
    }
}
