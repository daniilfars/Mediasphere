using Application.Interfaces;
using Application.Models;
using Application.Queries.SearchPosts;
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Logging;
using Shared.Domain;

namespace Infrastructure.Services;

internal sealed class ElasticPostSearchService : IPostSearchService
{
    private readonly ElasticsearchClient client;
    private readonly ILogger<ElasticPostSearchService> logger;

    public ElasticPostSearchService(ElasticsearchClient _client, ILogger<ElasticPostSearchService> _logger)
    {
        client = _client;
        logger = _logger;
    }

    public async Task<Result<SearchPostsResponse>> SearchAsync(string searchTerm, int page, int pageSize, CancellationToken cancellationToken)
    {
        var response = await client.SearchAsync<PostSearchDocument>(s => s
            .From((page - 1) * pageSize)
            .Size(pageSize)
            .Query(q => q.Match(m => m.Field(f => f.Content).Query(searchTerm))), cancellationToken);

        if(!response.IsValidResponse)
        {
            logger.LogError("Не удалось загрузить результаты поиска пользователей: {DebugInformation}", response.DebugInformation);
            return Result<SearchPostsResponse>.Failure("Поиск временно не работает");
        }

        var items = response.Documents.Select(d => new PostSearchItem(d.Id, d.AuthorId, d.UserName, d.Content, d.Likes, d.Comments, d.ImageUrl, d.CreatedAt)).ToList();

        return Result<SearchPostsResponse>.Success(new SearchPostsResponse(items, (int)response.Total, page, pageSize));
    }
}
