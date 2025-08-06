using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Core.Utilities;
using Microsoft.EntityFrameworkCore;

namespace CredentialModule.Domain.Entities;

[Table("PendingRegistration"), Index(nameof(Email), IsUnique = true)]
public class PendingRegistrationEntity : BaseUpdatableEntity
{
    [Required, MaxLength(255)]
    public required string Fullname { get; set; }

    [Required, MaxLength(128)]
    public required string Email { get; set; }

    [Required, MaxLength(64)]
    public required string Username { get; set; }

    [Required, MaxLength(255)]
    public required string PasswordHash { get; set; }

    public DateTime? VerifiedAt { get; set; }

    public static PendingRegistrationEntity Create(string email, string username, string fullname, string password)
    {
        return new PendingRegistrationEntity()
        {
            Fullname = fullname,
            Email = email,
            Username = username,
            PasswordHash = password.Hash(),
        };
    }

    public PendingRegistrationEntity Verify()
    {
        VerifiedAt = DateTime.UtcNow;
        return this;
    }
}
