using Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CredentialModule.Domain.Entities;

[Table("UserRoles")]
public class UserRoleEntity : BaseEntity
{
    [Required]
    public required string RoleId { get; set; }
    public RoleEntity? Role { get; set; }

    [Required]
    public required string UserId { get; set; }
}
