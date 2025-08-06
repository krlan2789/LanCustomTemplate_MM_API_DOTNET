using RagModule.Application.Abstractions;
using RagModule.Domain.Chunks;

namespace RagModule.Infrastructure.Orchestrators;

public class CatalogRagProvider(IEmbeddingService embedding, IVectorStoreService vector, IChatService chat) : IBaseRagProvider
{
    private readonly IEmbeddingService _embedding = embedding;
    private readonly IVectorStoreService _vector = vector;
    private readonly IChatService _chat = chat;

    public async Task<string> AskAsync(string query, CancellationToken ct = default)
    {
        var vector = await _embedding.GenerateEmbeddingAsync(query, ct);

        var topChunks = await _vector.SearchSimilarAsync(nameof(CatalogChunk), vector, 5, ct);

        var context = string.Join("\n", topChunks.Select(p => p.Content));
        var prompt = $"Based on the following products:\n{context}\n\nAnswer this: {query}";

        return await _chat.GetChatCompletionAsync(prompt, ct);
    }
}
