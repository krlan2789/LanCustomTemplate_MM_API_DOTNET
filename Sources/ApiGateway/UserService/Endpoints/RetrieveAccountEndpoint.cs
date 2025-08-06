using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contracts.Public.Dtos.Responses;
using Shared.Contracts.Public.Interfaces;
using UserModule.Application.Dtos;
using UserModule.Application.Factories;
using UserModule.Application.Queries;

namespace ApiGateway.UserService.Endpoints;

public static class RetrieveAccountEndpoint
{
    public static void MapRetrieveAccountEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/", async (
            HttpContext httpContext,
            ITokenService tokenService,
            UserHandlerFactory handlerFactory) =>
        {
            try
            {
                var username = "" + tokenService.GetUsername(tokenService.GetToken(httpContext));
                var queryHandler = handlerFactory.GetHandler<RetrieveAuthorizedUserQueryHandler>();
                var currentUser = await queryHandler.Handle(new(username));
                if (currentUser == null) return Results.Unauthorized();
                return Results.Ok(new ResponseData<AuthorizedUserDto>("Success", currentUser));
            }
            catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .RequireAuthorization()
        .WithTags("User")
        .WithName("GetAccountSelf")
        .WithSummary("Get User Account (Authorized)")
        .WithDescription("Get authorized user account.")
        .Produces<ResponseData<AuthorizedUserDto>>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized);

        endpoints.MapGet("/{Username}", async (
            string Username,
            UserHandlerFactory handlerFactory) =>
        {
            try
            {
                var queryHandler = handlerFactory.GetHandler<RetrieveUserByUsernameQueryHandler>();
                var currentUser = await queryHandler.Handle(new(Username));
                if (currentUser == null) return Results.NotFound();
                return Results.Ok(new ResponseData<UserDto>("Success", currentUser));
            }
            catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .WithTags("User")
        .WithName("GetAccount")
        .WithSummary("Get User Account")
        .WithDescription("Get user account.")
        .Produces<ResponseData<UserDto>>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);
    }
}
