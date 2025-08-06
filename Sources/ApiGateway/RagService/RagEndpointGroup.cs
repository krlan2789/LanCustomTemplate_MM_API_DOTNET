using ApiGateway.RagService.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace ApiGateway.RagService;

public static class RagEndpointGroup
{
    public static void MapRagEndpointGroup(this IEndpointRouteBuilder endpoints)
    {
        var groupEndpoints = endpoints.MapGroup("/rag");
        groupEndpoints.MapAskCatalogEndpoint();
        groupEndpoints.MapAddCatalogChunkEndpoint();
        groupEndpoints.MapAskChatAiEndpoint();
    }
}