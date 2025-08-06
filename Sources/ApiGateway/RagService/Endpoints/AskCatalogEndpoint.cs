using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using RagModule.Application.Factories;
using RagModule.Application.Queries;
using Shared.Contracts.Public.Dtos.Responses;

namespace ApiGateway.RagService.Endpoints;

public static class AskCatalogEndpoint
{
    public static void MapAskCatalogEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/catalog/ask", async (
            AskCatalogQuery query,
            RagHandlerFactory handlerFactory) =>
        {
            try
            {
                var queryHandler = handlerFactory.GetHandler<AskCatalogQueryHandler>();
                var response = await queryHandler.Handle(query);
                return Results.Ok(new ResponseData<string>("Success", response));
            }
            catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .WithTags("RAG")
        .WithName("AskCatalog")
        .WithSummary("Ask Catalog")
        .WithDescription("Ask catalog to get answer.")
        .Produces<ResponseData<string>>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest);
    }
}
