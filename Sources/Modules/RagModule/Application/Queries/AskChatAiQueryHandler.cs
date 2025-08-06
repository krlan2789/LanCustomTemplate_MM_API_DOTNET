using Core.Abstractions;
using RagModule.Application.Abstractions;

namespace RagModule.Application.Queries;

public class AskChatAiQueryHandler(IChatService _chatService) : IQueryHandler<AskChatAiQuery, string>
{
    public async Task<string> Handle(AskChatAiQuery query)
    {
        return await _chatService.GetChatCompletionAsync(query.Prompt);
    }
}
