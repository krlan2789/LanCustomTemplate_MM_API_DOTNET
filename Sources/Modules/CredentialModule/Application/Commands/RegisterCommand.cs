using System.ComponentModel.DataAnnotations;

namespace CredentialModule.Application.Commands;

public record class RegisterCommand
(
    [Required][StringLength(250)] string Fullname,
    [Required][EmailAddress][StringLength(250)] string Email,
    [Required][MinLength(8)][MaxLength(128)] string Password,
    [Required][MinLength(8)][MaxLength(128)] string PasswordVerify,
    [MinLength(4)][MaxLength(128)] string? Username
);
