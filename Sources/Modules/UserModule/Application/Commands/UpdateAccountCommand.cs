using System.ComponentModel.DataAnnotations;

namespace UserModule.Application.Commands;

public record class UpdateAccountCommand
(
    [Required, MinLength(4), MaxLength(128)] string Username,
    [MaxLength(512)] string? Fullname = null,
    [MaxLength(32)] string? PhoneNumber = null
);
