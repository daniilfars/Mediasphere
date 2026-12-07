using Application.Interfaces;
using Application.Models;
using Elastic.Clients.Elasticsearch;
using Infrastructure.Search;

namespace Infrastructure.Services;

internal sealed class PostSearchIndexer(ElasticsearchClient client) : IPostSearchIndexer
{
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await client.DeleteAsync<PostSearchDocument>(id, cancellationToken);
        if (!response.IsValidResponse)
            throw new InvalidOperationException($"Не удалось удалить UserSearchDocument: {response.DebugInformation}");
    }

    public async Task IndexAsync(PostSearchDocument document, CancellationToken cancellationToken)
    {
        var response = await client.IndexAsync(document, cancellationToken);
        if (!response.IsValidResponse)
            throw new InvalidOperationException($"Не удалось проиндексировать UserSearchDocument: {response.DebugInformation}");
    }

    public async Task IncrementLikesAsync(Guid postId, int delta, CancellationToken cancellationToken)
    {
        var response = await client.UpdateAsync<PostSearchDocument, object>(PostIndex.Name, postId, u => u
            .Script(s => s
                .Source("long next = (ctx._source.likes ?: 0L) + params.delta; ctx._source.likes = next < 0L ? 0L : next;")
                .Params(p => p.Add("delta", (long)delta))), cancellationToken);


        if (!response.IsValidResponse && response.ApiCallDetails?.HttpStatusCode != 404)
        {
            throw new InvalidOperationException($"Не удалось обновить лайки поста {postId} в Elasticsearch: {response.DebugInformation}");
        }
    }
}
