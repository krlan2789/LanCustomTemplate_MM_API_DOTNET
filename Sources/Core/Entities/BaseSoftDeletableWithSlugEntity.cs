using Core.Utilities;
using System.ComponentModel.DataAnnotations;

namespace Core.Entities;

public abstract class BaseSoftDeletableWithSlugEntity : BaseSoftDeletableEntity
{
    [Required, MaxLength(255)]
    public string Slug { get; set; } = SlugHelper.Create("lan", 255);
}
