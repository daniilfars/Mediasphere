using Application.Models;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Analysis;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Search;

internal sealed class PostIndexInitializer(ElasticsearchClient client, ILogger<PostIndexInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var exists = await client.Indices.ExistsAsync(PostIndex.Name, cancellationToken);
        if (exists.Exists) return;

        var response = await client.Indices.CreateAsync(PostIndex.Name, c => c
            .Settings(s => s
                .Analysis(a => a
                    .Analyzers(an => an
                        .Custom("post_content_analyzer", ca => ca
                            .Tokenizer("standard")
                            .Filter(["lowercase", "russian_stop", "english_stop", "russian_stemmer", "english_stemmer"])))
                    .TokenFilters(tf => tf
                        .Stop("russian_stop", st => st.Stopwords(StopWordLanguage.Russian))
                        .Stop("english_stop", st => st.Stopwords(StopWordLanguage.English))
                        .Stemmer("russian_stemmer", st => st.Language("russian"))
                        .Stemmer("english_stemmer", st => st.Language("english")))))
            .Mappings(m => m
                .Properties<PostSearchDocument>(p => p
                    .Keyword(f => f.Id)
                    .Keyword(f => f.AuthorId)
                    .Keyword(f => f.UserName)
                    .Text(f => f.Content, t => t
                        .Analyzer("post_content_analyzer"))
                    .LongNumber(f => f.Likes)
                    .LongNumber(f => f.Comments)
                    .Date(f => f.CreatedAt)
                    .Keyword(f => f.ImageUrl, k => k.Index(false)))), cancellationToken);

        if (!response.IsValidResponse && response.ElasticsearchServerError?.Error?.Type != "resource_already_exists_exception")
        {
            throw new InvalidOperationException($"Не удалось создать индекс: {response.DebugInformation}");
        }

        logger.LogInformation("Индекс {Index} создан", PostIndex.Name);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
