using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using RagModule.Infrastructure.Configurations;

namespace RagModule.Infrastructure.VectorStores;

public class VectorDbInitializer : IHostedService
{
    private readonly QdrantClient _client;
    private readonly ILogger<VectorDbInitializer> _logger;
    private readonly ushort _vectorSize;
    private readonly HashSet<string> _collections = [];

    public VectorDbInitializer(IConfiguration config, QdrantClient client, ILogger<VectorDbInitializer> logger)
    {
        var ragSettings = config.GetSection("RagSettings").Get<RagSettings>() ?? throw new InvalidOperationException("RAG Settings missing");
        _vectorSize = ragSettings.Onnx.VectorSize;
        if (ragSettings.Qdrant.Collections != null)
        {
            foreach (var coll in ragSettings.Qdrant.Collections)
            {
                _collections.Add(coll);
            }
        }
        _client = client;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        foreach (var collection in _collections)
        {
            var exists = await _client.CollectionExistsAsync(collection, cancellationToken: cancellationToken);
            if (exists) continue;
            await _client.CreateCollectionAsync(collection, new VectorParams
            {
                Size = _vectorSize, // Match your embedding vector size
                Distance = Distance.Cosine
            }, cancellationToken: cancellationToken);
            _logger.LogInformation("Qdrant collections.'{Collection}' created successfully.", collection);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}