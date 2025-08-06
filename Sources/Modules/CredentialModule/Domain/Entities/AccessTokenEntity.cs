using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CredentialModule.Domain.Entities;

[Table("AccessTokens"), Index(nameof(Token), IsUnique = true)]
public class AccessTokenEntity : BaseEntity
{
    [Required]
    public required string Token { get; set; }

    [Required]
    public required string UserId { get; set; }

    public static AccessTokenEntity Create(string token, string userId)
    {
        return new AccessTokenEntity
        {
            Token = token,
            UserId = userId
        };
    }
}
