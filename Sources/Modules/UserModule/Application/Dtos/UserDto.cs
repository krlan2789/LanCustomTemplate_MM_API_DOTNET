namespace UserModule.Application.Dtos;

public record class UserDto
(
    string Fullname,
    string Username,
    DateTime CreatedAt
);
