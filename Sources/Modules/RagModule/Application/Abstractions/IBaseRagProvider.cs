namespace RagModule.Application.Abstractions;

public interface IBaseRagProvider
{
    public Task<string> AskAsync(string prompt, CancellationToken ct = default);
}
