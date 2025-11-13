namespace BackendAwSmartstay.API.Shared.Domain.Model.Entities;

/// <summary>
///     Provides a base entity with an integer identifier for aggregate roots.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; protected set; }
}
