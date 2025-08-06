using Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CredentialModule.Domain.Entities;

[Table("RefreshTokens")]
public class RefreshTokenEntity : BaseEntity
{
    [Required]
    public required string Token { get; set; }

    [Required]
    public required string UserId { get; set; }

    public DateTime ExpiredAt { get; set; } = DateTime.UtcNow.AddDays(30); // Default expiration of 30 days
    public DateTime? RevokedAt { get; set; } = null;
}
