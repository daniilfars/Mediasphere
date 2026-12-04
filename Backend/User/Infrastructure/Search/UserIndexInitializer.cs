using Application.Models;
using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Search;

internal sealed class UserIndexInitializer(ElasticsearchClient client, ILogger<UserIndexInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var exists = await client.Indices.ExistsAsync(UserIndex.Name, cancellationToken);
        if (exists.Exists) return;

        var response = await client.Indices.CreateAsync(UserIndex.Name, c => c
            .Settings(s => s
                .Analysis(a => a
                    .Tokenizers(t => t
                        .EdgeNGram("username_edge_tokenizer", e => e.MinGram(1).MaxGram(30)))
                    .Analyzers(an => an
                        .Custom("username_index_analyzer", ca => ca
                            .Tokenizer("username_edge_tokenizer")
                            .Filter(["lowercase"]))
                        .Custom("username_search_analyzer", ca => ca
                            .Tokenizer("keyword")
                            .Filter(["lowercase"])))))
            .Mappings(m => m
                .Properties<UserSearchDocument>(p => p
                    .Text(f => f.UserName, t => t
                        .Analyzer("username_index_analyzer")
                        .SearchAnalyzer("username_search_analyzer")))), cancellationToken);

        if (!response.IsValidResponse && response.ElasticsearchServerError?.Error!.Type != "resource_already_exists_exception")
        {
            throw new InvalidOperationException($"Не удалось создать индекс: {response.DebugInformation}");
        }

        logger.LogInformation("Индекс {Index} создан", UserIndex.Name);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
