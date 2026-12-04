using Application.Consumers;
using Application.Interfaces;
using Infrastructure.Data;
using Shared.Observability;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Elastic.Clients.Elasticsearch;
using Application.Models;
using Infrastructure.Search;
using Infrastructure.Services;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddUserInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var elasticUri = configuration.GetConnectionString("Elasticsearch") ?? throw new InvalidOperationException("ConnectionStrings:Elasticsearch не найден"); ;
        
        var settings = new ElasticsearchClientSettings(new Uri(elasticUri))
            .DefaultMappingFor<UserSearchDocument>(m => m
                .IndexName(UserIndex.Name)
                .IdProperty(x => x.Id));

        services.AddSingleton(new ElasticsearchClient(settings));
        services.AddHostedService<UserIndexInitializer>();
        services.AddScoped<IUserSearchIndexer, UserSearchIndexer>();
        services.AddScoped<IUserSearchService, ElasticUserSearchService>();

        services.AddDbContext<UserDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserDbContext>(provider => provider.GetRequiredService<UserDbContext>());

        services.AddMassTransit(x =>
        {
            x.AddConsumer<KeycloakRegisterConsumer>();
            x.AddConsumer<UserCreatedConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.UseConsumeFilter(typeof(MassTransitConsumeLoggingFilter<>), context);
                cfg.Host(configuration["RabbitMQ:Host"] ?? "rabbitmq", "/", h =>
                {
                    h.Username(configuration["RabbitMQ:Username"] ?? "guest");
                    h.Password(configuration["RabbitMQ:Password"] ?? "guest");
                });

                cfg.UseRawJsonSerializer();

                cfg.UseMessageRetry(r => r.Exponential(
                    4,
                    TimeSpan.FromSeconds(2),
                    TimeSpan.FromSeconds(30),
                    TimeSpan.FromSeconds(3)
                ));

                cfg.ReceiveEndpoint("KeycloakRegister", e =>
                {
                    e.ConfigureConsumer<KeycloakRegisterConsumer>(context);
                    e.Bind("amq.topic", b =>
                    {
                        b.RoutingKey = "#";
                        b.ExchangeType = "topic";
                        b.Durable = true;
                    });
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}