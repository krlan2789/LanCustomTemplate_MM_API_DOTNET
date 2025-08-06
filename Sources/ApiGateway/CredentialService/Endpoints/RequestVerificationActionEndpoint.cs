using CredentialModule.Application.Abstractions;
using CredentialModule.Application.Commands;
using CredentialModule.Application.Factories;
using CredentialModule.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Shared.Contracts.Public.Dtos.Responses;
using Shared.Contracts.Public.Interfaces;

namespace ApiGateway.CredentialService.Endpoints;

public static class RequestVerificationActionEndpoint
{
    public static void MapRequestVerificationActionEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPatch("/{verificationType}", async (
            [FromRoute] VerificationTypeEnum verificationType,
            HttpContext httpContext,
            ITokenService tokenService,
            CredentialHandlerFactory handlerFactory
        ) =>
        {
            try
            {
                var token = "" + tokenService.GetToken(httpContext);
                var username = tokenService.GetUsername(token);
                var email = tokenService.GetEmail(token);
                var sendVerificationCommandHandler = handlerFactory.GetHandler<SendVerificationCommandHandler>();
                var host = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/api/verification";
                await sendVerificationCommandHandler.Handle(new(token, verificationType, email, username, host));
                return Results.Ok(new BaseResponse($"Check your email to confirm {GenerateMessage(verificationType)}."));
            }
            catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .RequireAuthorization()
        .WithTags("Auth")
        .WithName("RequestVerificationUpdate")
        .WithSummary("Request Verification (Update)")
        .WithDescription("Request to updating account data, status, etc.")
        .Produces<BaseResponse>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest);

        endpoints.MapDelete("/{verificationType}", async (
            [FromRoute] VerificationTypeEnum verificationType,
            HttpContext httpContext,
            ITokenService tokenService,
            CredentialHandlerFactory handlerFactory
        ) =>
        {
            try
            {
                var token = "" + tokenService.GetToken(httpContext);
                var username = tokenService.GetUsername(token);
                var email = tokenService.GetEmail(token);
                var sendVerificationCommandHandler = handlerFactory.GetHandler<SendVerificationCommandHandler>();
                var host = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/api/verification";
                await sendVerificationCommandHandler.Handle(new(token, verificationType, email, username, host));
                return Results.Ok(new BaseResponse(GenerateMessage(verificationType)));
            }
            catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .RequireAuthorization()
        .WithTags("Auth")
        .WithName("RequestVerificationDelete")
        .WithSummary("Request Verification (Delete)")
        .WithDescription("Request to delete an account.")
        .Produces<BaseResponse>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest);
    }

    public static string GenerateMessage(VerificationTypeEnum verificationType)
    {
        return $"Check your email to confirm " + verificationType switch
        {
            VerificationTypeEnum.EmailChange => "email change",
            VerificationTypeEnum.PhoneNumberChange => " phone number change",
            VerificationTypeEnum.PasswordReset => "password reset",
            VerificationTypeEnum.AccountRecovery => "account recovery",
            VerificationTypeEnum.AccountDeletion => "account deletion",
            _ => throw new NotImplementedException("Invalid verification type")
        } + ".";
    }
}
