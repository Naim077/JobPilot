namespace JP.Entities.Common;

/// <summary>
/// Marker interface for entities supporting soft deletion via <c>deleted_at</c>.
/// Per database specification, only <c>app_users</c>, <c>documents</c>, and <c>applications</c> carry <c>deleted_at</c>.
/// </summary>
public interface ISoftDeletable
{
    DateTimeOffset? DeletedAt { get; set; }
}
