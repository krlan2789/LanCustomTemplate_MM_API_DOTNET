using UserModule.Domain.Enums;

namespace UserModule.Application.Dtos;

public record class AuthorizedUserDto
(
    string Fullname,
    string Email,
    string Username,
    string? PhoneNumber,
    AccountStatusEnum AccountStatus
);