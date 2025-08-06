using CredentialModule.Application.Commands;
using CredentialModule.Application.Factories;
using CredentialModule.Application.Queries;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contracts.Public.Dtos.Responses;
using Shared.Contracts.Public.Interfaces;

namespace ApiGateway.CredentialService.Endpoints;

public static class LoginEndpoint
{
    public static void MapLoginEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/login", async (
            LoginCommand command,
            ITokenService tokenService,
            CredentialHandlerFactory handlerFactory) =>
        {
            try
            {
                var commandHandler = handlerFactory.GetHandler<LoginCommandHandler>();
                await commandHandler.Handle(command);

                var fetchUserQueryHandler = handlerFactory.GetHandler<FetchUserByUsernameQueryHandler>();
                var currentUser = await fetchUserQueryHandler.Handle(new(command.Username)) ?? throw new InvalidOperationException("User not found");

                var token = tokenService.Generate30DaysToken(currentUser.Id, currentUser.Username, currentUser.Email);
                var createTokenCommandHandler = handlerFactory.GetHandler<CreateAccessTokenCommandHandler>();
                await createTokenCommandHandler.Handle(new(currentUser.Id, token));

                return Results.Ok(new ResponseToken("Login Successfully", token));
            }
            catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .WithTags("Auth")
        .WithName("Login")
        .WithSummary("Login")
        .WithDescription("Login to get token for credential.")
        .Produces<ResponseToken>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest);
    }
}
