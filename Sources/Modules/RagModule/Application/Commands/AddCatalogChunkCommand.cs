namespace RagModule.Application.Commands;

public record class AddCatalogChunkCommand(
    string Id,
    string Content
);