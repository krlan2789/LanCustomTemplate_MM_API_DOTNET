using Google.Protobuf.Collections;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using RagModule.Application.Abstractions;
using RagModule.Domain.Chunks;

namespace RagModule.Infrastructure.VectorStores;

public class QdrantVectorStoreService(QdrantClient client) : IVectorStoreService
{
    private readonly QdrantClient _client = client;

    public async Task UpsertAsync(string collection, CatalogChunk chunk, CancellationToken ct = default)
    {
        var point = new PointStruct
        {
            Id = Guid.Parse(chunk.Id),
            Vectors = chunk.Embedding
        };

        // Create a new payload dictionary and populate it
        var payload = new MapField<string, Value>
        {
            ["content"] = new() { StringValue = chunk.Content }
        };

        // Use the SetPayloadAsync method to set the payload since the Payload property is read-only
        await _client.SetPayloadAsync(collection, payload, Guid.Parse(chunk.Id), cancellationToken: ct);

        // Upsert the point
        await _client.UpsertAsync(collection, [point], cancellationToken: ct);
    }

    public async Task<IEnumerable<CatalogChunk>> SearchSimilarAsync(string collection, float[] queryVector, byte topK = 5, CancellationToken ct = default)
    {
        var result = await _client.SearchAsync(
            collection,
            queryVector,
            limit: topK,
            cancellationToken: ct
        );

        return result.Select(p => new CatalogChunk
        {
            Id = p.Id.ToString(),
            Content = p.Payload["content"].StringValue
        });
    }
}
