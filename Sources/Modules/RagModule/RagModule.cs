using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using RagModule.Application.Abstractions;
using RagModule.Application.Factories;
using RagModule.Application.Queries;
using RagModule.Infrastructure.Chats;
using RagModule.Infrastructure.Configurations;
using RagModule.Infrastructure.Embeddings;
using RagModule.Infrastructure.Orchestrators;
using RagModule.Infrastructure.VectorStores;

namespace RagModule;

public static class RagModule
{
    public static IServiceCollection AddRagModule(this IServiceCollection services, IConfiguration configuration, string moduleRootPath)
    {
        // Add configuration to the container
        services.Configure<RagSettings>(configuration.GetSection("RagSettings"));

        // Register Embedding Service
        services.AddSingleton<IEmbeddingService>(_ => new OnnxEmbeddingService(moduleRootPath, configuration));

        // Register Qdrant Vector Store
        services.AddSingleton(_ =>
        {
            var qdrantSettings = configuration.GetSection("RagSettings").Get<RagSettings>()?.Qdrant
                ?? throw new InvalidOperationException("Qdrant Settings missing");
            var channel = QdrantChannel.ForAddress(
                $"{qdrantSettings.Host}:{qdrantSettings.Port}",
                new ClientConfiguration { ApiKey = qdrantSettings.ApiKey }
            );
            var grpcClient = new QdrantGrpcClient(channel);
            var client = new QdrantClient(grpcClient);
            return client;
        });
        services.AddSingleton<IVectorStoreService, QdrantVectorStoreService>();
        services.AddHostedService<VectorDbInitializer>();

        // Register AI Chat Service
        services.AddHttpClient<GeminiChatService>(nameof(GeminiChatService));
        services.AddSingleton<IChatService, GeminiChatService>();

        // Register Orchestrators
        services.AddScoped<IBaseRagProvider, CatalogRagProvider>();
        services.AddSingleton<RagHandlerFactory>();
        services.Scan(scan => scan
            .FromAssemblies(typeof(AskCatalogQueryHandler).Assembly)
            .AddClasses(classes => classes.Where(type => type.Name.EndsWith("CommandHandler") || type.Name.EndsWith("QueryHandler")))
            .AsSelf()
            .WithScopedLifetime());

        return services;
    }
}
