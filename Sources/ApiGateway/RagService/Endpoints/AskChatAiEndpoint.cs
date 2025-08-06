using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using RagModule.Application.Factories;
using RagModule.Application.Queries;
using Shared.Contracts.Public.Dtos.Responses;

namespace ApiGateway.RagService.Endpoints;

public static class AskChatAiEndpoint
{
    public static void MapAskChatAiEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/chatai/ask", async (
            AskChatAiQuery query,
            RagHandlerFactory handlerFactory) =>
        {
            try
            {
                var queryHandler = handlerFactory.GetHandler<AskChatAiQueryHandler>();
                var response = await queryHandler.Handle(query);
                Console.WriteLine($"Chat AI Response: {response}");
                return Results.Ok(new ResponseData<string>("Success", response));
            }
            catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .WithTags("RAG")
        .WithName("AskChatAI")
        .WithSummary("Ask to Chat AI")
        .WithDescription("Ask Chat AI to get answer.")
        .Produces<ResponseData<string>>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest);
    }
}
