using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Core.Utilities;
using CredentialModule.Domain.Enums;

namespace CredentialModule.Domain.Entities;

[Table("VerificationTokens")]
public class VerificationTokenEntity : BaseUpdatableEntity
{
    [Required]
    public required string Token { get; set; } = string.Empty;

    [Required, MaxLength(128)]
    public required string Email { get; set; } = string.Empty;

    [Required]
    public required VerificationTypeEnum VerificationType { get; set; }

    public string? UserId { get; set; }

    public DateTime? VerifiedAt { get; set; }
    public DateTime ExpiredAt { get; set; } = DateTime.UtcNow.AddHours(1);

    public static VerificationTokenEntity Create(string email, string username, VerificationTypeEnum verificationType, string? userId = null, float expirationMinutes = 60)
    {
        var now = DateTime.UtcNow;
        var entity = new VerificationTokenEntity
        {
            Email = email,
            Token = SlugHelper.Create($"{username}-{(byte)verificationType}-{Guid.NewGuid()}", 128),
            VerificationType = verificationType,
            ExpiredAt = now.AddMinutes(expirationMinutes),
            CreatedAt = now,
        };
        if (userId != null) entity.UserId = userId;
        return entity;
    }

    public VerificationTokenEntity Verify()
    {
        VerifiedAt = DateTime.UtcNow;
        return this;
    }
}
