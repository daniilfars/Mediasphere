using Application.Interfaces;
using Application.Models;
using MassTransit;
using Shared.Contracts;

namespace Application.Consumers;

public class PostCreatedConsumer : IConsumer<PostCreated>
{
    private readonly IPostSearchIndexer _postSearchIndexer;

    public PostCreatedConsumer(IPostSearchIndexer postSearchIndexer)
    {
        _postSearchIndexer = postSearchIndexer;
    }

    public async Task Consume(ConsumeContext<PostCreated> context)
    {
        await _postSearchIndexer.IndexAsync(new PostSearchDocument {
            Id = context.Message.Id,
            AuthorId = context.Message.AuthorId,
            UserName = context.Message.UserName,
            Content = context.Message.Content,
            Likes = context.Message.Likes,
            Comments = context.Message.Comments,
            ImageUrl = context.Message.ImageUrl,
            CreatedAt = context.Message.CreatedAt
        }, context.CancellationToken);
    }
}
