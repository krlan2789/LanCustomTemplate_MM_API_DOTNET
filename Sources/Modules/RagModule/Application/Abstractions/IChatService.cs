namespace RagModule.Application.Abstractions;

public interface IChatService
{
    public Task<string> GetChatCompletionAsync(string prompt, CancellationToken ct = default);
}