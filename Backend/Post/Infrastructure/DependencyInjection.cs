using Application.Consumers;
using Application.Interfaces;
using Application.Models;
using Elastic.Clients.Elasticsearch;
using Infrastructure.Data;
using Infrastructure.Search;
using Infrastructure.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;
using Shared.Observability;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPostInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var elasticUri = configuration.GetConnectionString("Elasticsearch") ?? throw new InvalidOperationException("ConnectionStrings:Elasticsearch не найден"); ;

        var settings = new ElasticsearchClientSettings(new Uri(elasticUri))
            .DefaultMappingFor<PostSearchDocument>(m => m
                .IndexName(PostIndex.Name)
                .IdProperty(x => x.Id));

        services.AddSingleton(new ElasticsearchClient(settings));
        services.AddHostedService<PostIndexInitializer>();
        services.AddScoped<IPostSearchIndexer, PostSearchIndexer>();
        services.AddScoped<IPostSearchService, ElasticPostSearchService>();

        services.AddDbContext<PostDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IPostDbContext>(provider => provider.GetRequiredService<PostDbContext>());

        services.AddMassTransit(x =>
        {
            x.AddConsumer<LikeOnPostConsumer>();
            x.AddConsumer<LikeOnPostDeletedConsumer>();
            x.AddConsumer<CommentOnPostConsumer>();
            x.AddConsumer<CommentOnPostDeletedConsumer>();
            x.AddConsumer<PostCreatedConsumer>();
            x.AddConsumer<PostDeletedConsumer>();
            x.AddConsumer<LikeOnPostSearchConsumer>();
            x.AddConsumer<LikeOnPostSearchDeletedConsumer>();

            x.AddEntityFrameworkOutbox<PostDbContext>(f =>
            {
                f.UsePostgres();
                f.UseBusOutbox();
            });

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.UseConsumeFilter(typeof(MassTransitConsumeLoggingFilter<>), context);
                cfg.Host(configuration["RabbitMQ:Host"] ?? "rabbitmq", "/", h =>
                {
                    h.Username(configuration["RabbitMQ:Username"] ?? "guest");
                    h.Password(configuration["RabbitMQ:Password"] ?? "guest");
                });

                cfg.UseMessageRetry(r => r.Exponential(
                    4,
                    TimeSpan.FromSeconds(2),
                    TimeSpan.FromSeconds(30),
                    TimeSpan.FromSeconds(3)
                ));

                cfg.ConfigureEndpoints(context);
            });
        });

        var minioSettings = configuration.GetSection("Minio");
        var endpoint = minioSettings["Endpoint"]!;
        var accessKey = minioSettings["AccessKey"];
        var secretKey = minioSettings["SecretKey"];
        var bucketName = minioSettings["BucketName"]!;

        services.AddSingleton<IMinioClient>(m =>
            new MinioClient()
                .WithEndpoint(endpoint)
                .WithCredentials(accessKey, secretKey)
                .Build());

        services.AddSingleton<IImageStorageService>(sp =>
            new ImageStorageService(sp.GetRequiredService<IMinioClient>(), bucketName));

        return services;
    }
}