using Core.Abstractions;
using RagModule.Application.Abstractions;

namespace RagModule.Application.Queries;

public class AskCatalogQueryHandler(IBaseRagProvider _service) : IQueryHandler<AskCatalogQuery, string>
{
    public async Task<string> Handle(AskCatalogQuery query)
    {
        return await _service.AskAsync(query.Prompt);
    }
}
