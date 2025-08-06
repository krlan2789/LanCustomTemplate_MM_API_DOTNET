using CredentialModule.Application.Commands;
using CredentialModule.Application.Factories;
using CredentialModule.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contracts.Public.Dtos.Responses;
using Shared.Contracts.Public.Interfaces;
using Shared.Utilities;

namespace ApiGateway.CredentialService.Endpoints;

public static class RegisterEndpoint
{
    public static void MapRegisterEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/register", async (
            RegisterCommand command,
            HttpContext httpContext,
            ITokenService tokenService,
            CredentialHandlerFactory handlerFactory) =>
        {
            try
            {
                command = command with {
                    Username = string.IsNullOrWhiteSpace(command.Username) ? command.Email.EmailToUsername() : command.Username
                };

                var registerCommandHandler = handlerFactory.GetHandler<RegisterCommandHandler>();
                await registerCommandHandler.Handle(command);

                var sendVerificationCommandHandler = handlerFactory.GetHandler<SendVerificationCommandHandler>();
                var host = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/api/verification";
                await sendVerificationCommandHandler.Handle(new SendVerificationCommand("", VerificationTypeEnum.Registration, command.Email, command.Username, host));

                return Results.Ok(new BaseResponse("Registration Successfully"));
            } catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .WithTags("Auth")
        .WithName("Register")
        .WithSummary("Registration")
        .WithDescription("Create new account to use authorized endpoints.")
        .Produces<BaseResponse>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest);
    }
}
