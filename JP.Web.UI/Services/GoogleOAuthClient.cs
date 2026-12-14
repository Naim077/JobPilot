using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace JP.Web.UI.Services;

public sealed class GoogleOAuthClient
{
    private static readonly string[] RequiredScopes =
    [
        "openid",
        "email",
        "https://www.googleapis.com/auth/gmail.readonly"
    ];

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GoogleOAuthClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public string BuildAuthorizationUrl(string redirectUri, string state)
    {
        var clientId = GetRequiredSetting("GoogleOAuth:ClientId");

        var parameters = new Dictionary<string, string>
        {
            ["client_id"] = clientId,
            ["redirect_uri"] = redirectUri,
            ["response_type"] = "code",
            ["scope"] = string.Join(' ', RequiredScopes),
            ["access_type"] = "offline",
            ["include_granted_scopes"] = "true",
            ["prompt"] = "consent select_account",
            ["state"] = state
        };

        var query = string.Join("&", parameters.Select(x =>
            $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value)}"));

        return $"https://accounts.google.com/o/oauth2/v2/auth?{query}";
    }

    public async Task<GoogleOAuthTokenResponse> ExchangeCodeAsync(
        string authorizationCode,
        string redirectUri,
        CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, string>
        {
            ["code"] = authorizationCode,
            ["client_id"] = GetRequiredSetting("GoogleOAuth:ClientId"),
            ["client_secret"] = GetRequiredSetting("GoogleOAuth:ClientSecret"),
            ["redirect_uri"] = redirectUri,
            ["grant_type"] = "authorization_code"
        };

        using var response = await _httpClient.PostAsync(
            "https://oauth2.googleapis.com/token",
            new FormUrlEncodedContent(values),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            // Do not expose OAuth response bodies; they may contain sensitive provider metadata.
            throw new GoogleOAuthException(
                $"Google authorization-code exchange failed with HTTP {(int)response.StatusCode}.");
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var token = JsonSerializer.Deserialize<GoogleOAuthTokenResponse>(
            body, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        if (token is null || string.IsNullOrWhiteSpace(token.AccessToken))
            throw new GoogleOAuthException("Google did not return an access token.");

        if (string.IsNullOrWhiteSpace(token.RefreshToken))
            throw new GoogleOAuthException(
                "Google did not return a refresh token. Revoke the previous JobPilot Google grant and connect again with offline access.");

        return token;
    }

    public async Task<GmailUserProfile> GetGmailProfileAsync(
        string accessToken,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "https://gmail.googleapis.com/gmail/v1/users/me/profile");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new GoogleOAuthException(
                $"Google Gmail profile verification failed with HTTP {(int)response.StatusCode}. Verify Gmail API is enabled and readonly permission was granted.");
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<GmailUserProfile>(
                   body, new JsonSerializerOptions(JsonSerializerDefaults.Web))
               ?? throw new GoogleOAuthException("Google returned an empty Gmail profile.");
    }

    private string GetRequiredSetting(string key)
        => _configuration[key] is { Length: > 0 } value
            ? value
            : throw new GoogleOAuthException($"{key} is not configured in JobPilot Web UI user-secrets.");

}

public sealed class GoogleOAuthException : Exception
{
    public GoogleOAuthException(string message) : base(message) { }
}

public sealed class GoogleOAuthTokenResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = string.Empty;

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }

    [JsonPropertyName("scope")]
    public string? Scope { get; set; }

    [JsonPropertyName("token_type")]
    public string? TokenType { get; set; }
}

public sealed class GmailUserProfile
{
    [JsonPropertyName("emailAddress")]
    public string EmailAddress { get; set; } = string.Empty;

    [JsonPropertyName("messagesTotal")]
    public int MessagesTotal { get; set; }

    [JsonPropertyName("threadsTotal")]
    public int ThreadsTotal { get; set; }
}
