using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using RagModule.Application.Commands;
using RagModule.Application.Factories;
using Shared.Contracts.Public.Dtos.Responses;

namespace ApiGateway.RagService.Endpoints;

public static class AddCatalogChunkEndpoint
{
    public static void MapAddCatalogChunkEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/catalog/chunk", async (
            AddCatalogChunkCommand command,
            RagHandlerFactory handlerFactory) =>
        {
            try
            {
                var commandHandler = handlerFactory.GetHandler<AddCatalogChunkCommandHandler>();
                await commandHandler.Handle(command);
                return Results.Ok(new BaseResponse("Successful add catalog chunk"));
            }
            catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .WithTags("RAG")
        .WithName("AddCatalogChunk")
        .WithSummary("Add Catalog Chunk")
        .WithDescription("Add a new catalog chunk.")
        .Produces<BaseResponse>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest);
    }
}
