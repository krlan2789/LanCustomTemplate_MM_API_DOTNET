using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contracts.Public.Dtos.Responses;
using Shared.Contracts.Public.Interfaces;
using UserModule.Application.Commands;
using UserModule.Application.Factories;

namespace ApiGateway.UserService.Endpoints;

public static class ManageAccountEndpoint
{
    public static void MapManageAccountEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPut("/", async (
            UpdateAccountCommand command,
            HttpContext httpContext,
            ITokenService tokenService,
            UserHandlerFactory handlerFactory) =>
        {
            try
            {
                var username = "" + tokenService.GetUsername(tokenService.GetToken(httpContext));
                if (!string.IsNullOrEmpty(username) && command.Username == username)
                {
                    var commandHandler = handlerFactory.GetHandler<UpdateAccountCommandHandler>();
                    await commandHandler.Handle(command);
                    return Results.Ok(new BaseResponse("User account updated successfully."));
                }
                else
                {
                    return Results.Unauthorized();
                }
            }
            catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .RequireAuthorization()
        .WithTags("User")
        .WithName("UpdateAccount")
        .WithSummary("Update User Account")
        .WithDescription("Update authorized user account.")
        .Produces<BaseResponse>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized);
    }
}
