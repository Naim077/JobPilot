namespace JP.Web.UI.Models;

public sealed record GoogleOAuthState(
    string Nonce,
    Guid UserId,
    DateTimeOffset CreatedAtUtc);
