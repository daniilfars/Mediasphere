using Application.Interfaces;
using MassTransit;
using Shared.Contracts;

namespace Application.Consumers;

public class LikeOnPostSearchConsumer : IConsumer<LikeOnPost>
{
    private readonly IPostSearchIndexer _postSearchIndexer;

    public LikeOnPostSearchConsumer(IPostSearchIndexer postSearchIndexer)
    {
        _postSearchIndexer = postSearchIndexer;
    }

    public async Task Consume(ConsumeContext<LikeOnPost> context)
    {
        await _postSearchIndexer.IncrementLikesAsync(context.Message.PostId, 1, context.CancellationToken);
    }
}
