namespace RagModule.Application.Abstractions;

public interface IEmbeddingService
{
    public Task<float[]> GenerateEmbeddingAsync(string input, CancellationToken ct = default);
}
