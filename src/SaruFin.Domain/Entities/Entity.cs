namespace SaruFin.Domain.Entities;

public abstract class Entity
{
    public Guid Id { get; } = Guid.CreateVersion7();
}