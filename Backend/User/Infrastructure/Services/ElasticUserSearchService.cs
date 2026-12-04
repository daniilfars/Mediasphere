using Application.Interfaces;
using Application.Models;
using Application.Queries.SearchUsers;
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Logging;
using Shared.Domain;

namespace Infrastructure.Services;

internal sealed class ElasticUserSearchService : IUserSearchService
{
    private readonly ElasticsearchClient client;
    private readonly ILogger<ElasticUserSearchService> logger;

    public ElasticUserSearchService(ElasticsearchClient _client, ILogger<ElasticUserSearchService> _logger)
    {
        client = _client;
        logger = _logger;
    }

    public async Task<Result<SearchUsersResponse>> SearchAsync(string searchTerm, int page, int pageSize, CancellationToken cancellationToken)
    {
        var response = await client.SearchAsync<UserSearchDocument>(s => s
            .From((page - 1) * pageSize)
            .Size(pageSize)
            .Query(q => q.Match(m => m.Field(f => f.UserName).Query(searchTerm))), cancellationToken);

        if(!response.IsValidResponse)
        {
            logger.LogError("Не удалось загрузить результаты поиска пользователей: {DebugInformation}", response.DebugInformation);
            return Result<SearchUsersResponse>.Failure("Поиск временно не работает");
        }

        var items = response.Documents.Select(d => new UserSearchItem(d.Id, d.UserName)).ToList();

        return Result<SearchUsersResponse>.Success(new SearchUsersResponse(items, (int)response.Total, page, pageSize));
    }
}
