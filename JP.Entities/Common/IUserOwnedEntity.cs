namespace JP.Entities.Common;

/// <summary>
/// Marker interface for tenant-scoped entities owned by a specific user (<c>user_id</c>).
/// Used by EF Core global query filters to enforce tenant isolation.
/// </summary>
public interface IUserOwnedEntity
{
    Guid UserId { get; set; }
}
