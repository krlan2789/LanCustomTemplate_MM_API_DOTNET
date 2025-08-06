using Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CredentialModule.Domain.Entities;

[Table("Roles"), Index(nameof(Slug), IsUnique = true)]
public class RoleEntity : BaseSoftDeletableWithSlugEntity
{
    [Required, MaxLength(128)]
    public required string Name { get; set; }

    public ICollection<UserRoleEntity> UserRoles { get; set; } = [];
}
