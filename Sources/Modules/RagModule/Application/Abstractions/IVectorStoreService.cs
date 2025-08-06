using RagModule.Domain.Chunks;

namespace RagModule.Application.Abstractions;

public interface IVectorStoreService
{
    public Task UpsertAsync(string collection, CatalogChunk chunk, CancellationToken ct = default);
    public Task<IEnumerable<CatalogChunk>> SearchSimilarAsync(string collection, float[] queryVector, byte topK = 5, CancellationToken ct = default);
}
