using System.ComponentModel.DataAnnotations;

namespace JP.Web.Service.Contracts;

public sealed record RegisterRequest(
    [Required, StringLength(200)] string DisplayName,
    [Required, EmailAddress, StringLength(320)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password,
    string? Timezone = "UTC");

public sealed record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public sealed record AuthTokenResponse(
    Guid UserId,
    string Email,
    string DisplayName,
    string AccessToken,
    DateTimeOffset ExpiresAtUtc);
