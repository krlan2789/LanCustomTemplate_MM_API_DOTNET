using Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CredentialModule.Domain.Entities;

[Table("RateLimitTracking")]
public class RateLimitTracking : BaseUpdatableEntity
{
    [Required, MaxLength(32)]
    public required string IpAddress { get; set; }

    [Required]
    public required string Endpoint { get; set; }

    public int RequestCount { get; set; } = 0;

    [Required]
    public string? VisitorId { get; set; }

    public DateTime LastRequestedAt { get; set; } = DateTime.UtcNow;
}
