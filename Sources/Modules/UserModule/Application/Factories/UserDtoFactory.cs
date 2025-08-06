using UserModule.Application.Dtos;
using UserModule.Domain.Entities;

namespace UserModule.Application.Factories;

public static class UserDtoFactory
{
    public static UserDto ToDto(this UserEntity entity)
    {
        return new UserDto
        (
            entity.Fullname,
            entity.Username,
            entity.CreatedAt
        );
    }

    public static AuthorizedUserDto ToAuthorizedDto(this UserEntity entity)
    {
        return new AuthorizedUserDto
        (
            entity.Fullname,
            entity.Email,
            entity.Username,
            entity.PhoneNumber,
            entity.AccountStatus
        );
    }
}
