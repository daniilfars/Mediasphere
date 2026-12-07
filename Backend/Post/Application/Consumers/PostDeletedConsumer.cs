using Application.Interfaces;
using MassTransit;
using Shared.Contracts;

namespace Application.Consumers;

public class PostDeletedConsumer : IConsumer<PostDeleted>
{
    private readonly IPostSearchIndexer _postSearchIndexer;

    public PostDeletedConsumer(IPostSearchIndexer postSearchIndexer)
    {
        _postSearchIndexer = postSearchIndexer;
    }

    public async Task Consume(ConsumeContext<PostDeleted> context)
    {
        await _postSearchIndexer.DeleteAsync(context.Message.PostId, context.CancellationToken);
    }
}
