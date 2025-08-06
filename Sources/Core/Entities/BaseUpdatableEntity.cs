namespace Core.Entities;

public abstract class BaseUpdatableEntity : BaseEntity
{
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    protected virtual BaseUpdatableEntity Update()
    {
        UpdatedAt = DateTime.UtcNow;
        return this;
    }
}
