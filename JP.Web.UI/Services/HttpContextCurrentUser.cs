using System.Security.Claims;
using JP.DataAccess.Interface;

namespace JP.Web.UI.Services;

/// <summary>
/// Resolves the authenticated user's Guid from HttpContext for EF Core global query filters.
/// Supports a scoped override during account registration before the auth cookie is issued.
/// </summary>
public sealed class HttpContextCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private Guid? _overrideUserId;

    public HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            if (_overrideUserId.HasValue)
                return _overrideUserId;

            var claim = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(claim, out var parsed) ? parsed : null;
        }
    }

    public bool IsAuthenticated => UserId.HasValue;

    public void SetUserOverride(Guid userId) => _overrideUserId = userId;
}
