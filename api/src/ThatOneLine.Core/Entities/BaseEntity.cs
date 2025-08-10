namespace ThatOneLine.Core.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; private set; }
    public Instant CreatedAt { get; private set; }
    public Instant UpdatedAt { get; private set; }

    protected BaseEntity()
    {
        Id = Guid.CreateVersion7();
    }

    public void SetCreatedAt(Instant createdAt) => CreatedAt = createdAt;

    public void SetUpdatedAt(Instant updatedAt) => UpdatedAt = updatedAt;

    public override bool Equals(object? obj)
    {
        if (obj is not BaseEntity entity)
        {
            return false;
        }

        if (ReferenceEquals(this, entity))
        {
            return true;
        }

        if (GetType() != entity.GetType())
        {
            return false;
        }

        return Id == entity.Id;
    }

    public static bool operator ==(BaseEntity? a, BaseEntity? b)
    {
        if (a is null && b is null)
        {
            return true;
        }

        if (a is null || b is null)
        {
            return false;
        }

        return a.Equals(b);
    }

    public static bool operator !=(BaseEntity? a, BaseEntity? b) => !(a == b);

    public override int GetHashCode() => (GetType().Name + Id).GetHashCode();
}
