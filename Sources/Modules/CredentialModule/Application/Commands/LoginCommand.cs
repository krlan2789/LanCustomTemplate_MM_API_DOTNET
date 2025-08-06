using System.ComponentModel.DataAnnotations;

namespace CredentialModule.Application.Commands;

public record class LoginCommand
(
    [Required][MinLength(4)][MaxLength(128)] string Username,
    [Required][MinLength(8)][MaxLength(128)] string Password
);