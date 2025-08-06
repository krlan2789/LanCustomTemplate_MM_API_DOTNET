using CredentialModule.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CredentialModule.Application.Commands;

public record class BaseVerificationCommand
(
    [Required][FromRoute] VerificationTypeEnum VerificationType,
    [Required][FromRoute] string VerificationToken,
    [FromRoute] string? AccessToken = null
);
