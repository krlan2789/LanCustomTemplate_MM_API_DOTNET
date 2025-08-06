namespace CredentialModule.Application.Commands;

public record class CreateAccessTokenCommand
(
    string UserId,
    string Token
);