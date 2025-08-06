using CredentialModule.Application.Commands;
using CredentialModule.Application.Factories;
using CredentialModule.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contracts.Public.Dtos.Responses;

namespace ApiGateway.CredentialService.Endpoints;

public static class EmailVerificationEndpoint
{
    public static void MapEmailVerificationEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/{VerificationType}/{VerificationToken}/{accessToken?}", async (
            [AsParameters] BaseVerificationCommand command,
            //[FromRoute, Description("Verification Type")] VerificationTypeEnum verificationType,
            //[FromRoute, Description("Verification Token")] string verificationToken,
            //[FromRoute, Description("Access Token")] string? accessToken,
            CredentialHandlerFactory handlerFactory) =>
        {
            try
            {
                //BaseVerificationCommand command = new(verificationType, verificationToken, accessToken);

                switch (command.VerificationType)
                {
                    case VerificationTypeEnum.Registration:
                        var verifyRegistrationCommandHandler = handlerFactory.GetHandler<VerifyRegistrationCommandHandler>();
                        await verifyRegistrationCommandHandler.Handle(new(command.VerificationType, command.VerificationToken));
                        break;
                    case VerificationTypeEnum.EmailChange:
                        if (string.IsNullOrWhiteSpace(command.AccessToken)) throw new InvalidOperationException("Incomplete parameters");
                        var verifyEmailChangeCommandHandler = handlerFactory.GetHandler<VerifyEmailChangeCommandHandler>();
                        await verifyEmailChangeCommandHandler.Handle(new(command.VerificationType, command.VerificationToken, command.AccessToken));
                        break;
                    case VerificationTypeEnum.PasswordReset:
                        if (string.IsNullOrWhiteSpace(command.AccessToken)) throw new InvalidOperationException("Incomplete parameters");
                        var verifyPasswordResetCommandHandler = handlerFactory.GetHandler<VerifyPasswordResetCommandHandler>();
                        await verifyPasswordResetCommandHandler.Handle(new(command.VerificationType, command.VerificationToken, command.AccessToken));
                        break;
                    case VerificationTypeEnum.AccountRecovery:
                        if (string.IsNullOrWhiteSpace(command.AccessToken)) throw new InvalidOperationException("Incomplete parameters");
                        var verifyAccountRecoveryCommandHandler = handlerFactory.GetHandler<VerifyAccountRecoveryCommandHandler>();
                        await verifyAccountRecoveryCommandHandler.Handle(new(command.VerificationType, command.VerificationToken, command.AccessToken));
                        break;
                    case VerificationTypeEnum.AccountDeletion:
                        if (string.IsNullOrWhiteSpace(command.AccessToken)) throw new InvalidOperationException("Incomplete parameters");
                        var verifyAccountDeletionCommandHandler = handlerFactory.GetHandler<VerifyAccountDeletionCommandHandler>();
                        await verifyAccountDeletionCommandHandler.Handle(new(command.VerificationType, command.VerificationToken, command.AccessToken));
                        break;
                    default:
                        throw new InvalidOperationException("Invalid verification type");
                }
                return Results.Ok(new BaseResponse("Verification successful"));
            }
            catch (Exception e)
            {
                return Results.BadRequest(new ResponseError(e.Message));
            }
        })
        .WithTags("Auth")
        .WithName("Verify Registration")
        .WithSummary("Verify Registration")
        .WithDescription("Verify registration with token and verification token.")
        .Produces<BaseResponse>(StatusCodes.Status200OK)
        .Produces<ResponseError>(StatusCodes.Status400BadRequest);
    }
}
