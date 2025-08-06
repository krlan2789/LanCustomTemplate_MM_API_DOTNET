namespace Core.Entities;

public abstract class BaseSoftDeletableEntity : BaseUpdatableEntity
{
    public DateTime? DeletedAt { get; set; }

    public virtual BaseSoftDeletableEntity Delete()
    {
        DeletedAt = DateTime.UtcNow;
        return this;
    }
}
