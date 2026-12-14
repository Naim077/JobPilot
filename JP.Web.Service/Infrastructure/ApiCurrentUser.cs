using System.Security.Claims;
using JP.DataAccess.Interface;

namespace JP.Web.Service.Infrastructure;

public sealed class ApiCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;
    private readonly IHostEnvironment _environment;
    private Guid? _overrideUserId;

    public ApiCurrentUser(
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
        _environment = environment;
    }

    public void SetUserOverride(Guid userId) => _overrideUserId = userId;

    public Guid? UserId
    {
        get
        {
            if (_overrideUserId.HasValue)
                return _overrideUserId;

            var ctx = _httpContextAccessor.HttpContext;
            var rawClaim = ctx?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? ctx?.User?.FindFirstValue("sub");

            if (Guid.TryParse(rawClaim, out var claimGuid))
                return claimGuid;

            if (_environment.IsDevelopment() &&
                _configuration.GetValue<bool>("DevAuth:AllowHeaderUserId") &&
                ctx?.Request.Headers.TryGetValue("X-User-Id", out var hdr) == true &&
                Guid.TryParse(hdr.FirstOrDefault(), out var headerGuid))
            {
                return headerGuid;
            }

            return null;
        }
    }

    public bool IsAuthenticated => UserId.HasValue;
}
