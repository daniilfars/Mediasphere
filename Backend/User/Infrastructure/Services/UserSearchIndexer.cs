using Application.Interfaces;
using Application.Models;
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

internal sealed class UserSearchIndexer(ElasticsearchClient client) : IUserSearchIndexer
{
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await client.DeleteAsync<UserSearchDocument>(id, cancellationToken);
        if (!response.IsValidResponse)
            throw new InvalidOperationException($"Не удалось удалить UserSearchDocument: {response.DebugInformation}");
    }

    public async Task IndexAsync(Guid id, string userName, CancellationToken cancellationToken)
    {
        var response = await client.IndexAsync(new UserSearchDocument { Id = id, UserName = userName }, cancellationToken);
        if (!response.IsValidResponse)
            throw new InvalidOperationException($"Не удалось проиндексировать UserSearchDocument: {response.DebugInformation}");
    }
}
