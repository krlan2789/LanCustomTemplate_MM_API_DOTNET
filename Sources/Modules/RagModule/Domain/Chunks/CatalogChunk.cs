namespace RagModule.Domain.Chunks;

public class CatalogChunk
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Content { get; set; } = default!;
    public float[] Embedding { get; set; } = default!;
}
