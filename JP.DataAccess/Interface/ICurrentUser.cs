namespace JP.DataAccess.Interface;

/// <summary>
/// Scoped service supplying the authenticated user's identifier for EF Core global query filters.
/// Background workers set the user context explicitly per job; admin tools call <c>IgnoreQueryFilters()</c>.
/// </summary>
public interface ICurrentUser
{
    Guid? UserId { get; }
    bool IsAuthenticated { get; }
}
