using Application.Interfaces;
using MassTransit;
using Shared.Contracts;

namespace Application.Consumers;

public class LikeOnPostSearchDeletedConsumer : IConsumer<LikeOnPostDeleted>
{
    private readonly IPostSearchIndexer _postSearchIndexer;

    public LikeOnPostSearchDeletedConsumer(IPostSearchIndexer postSearchIndexer)
    {
        _postSearchIndexer = postSearchIndexer;
    }

    public async Task Consume(ConsumeContext<LikeOnPostDeleted> context)
    {
        await _postSearchIndexer.IncrementLikesAsync(context.Message.PostId, -1, context.CancellationToken);
    }
}
